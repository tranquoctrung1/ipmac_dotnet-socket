using Ipmac_dotNET_socket.Action;
using Ipmac_dotNET_socket.ConfigClass;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Ipmac_dotNET_socket.Controller
{
    /// <summary>
    /// Watches C:\PMAC\DATA (OriginPath) for NNNN_NN.dat changes.
    /// Each channel fires immediately after its 500 ms debounce — no queue, no batch wait.
    /// If a channel is already being processed when its debounce fires again, the new trigger
    /// is dropped (the in-progress run already holds the latest snapshot).
    /// </summary>
    public class FileWatcherController
    {
        private static readonly Regex DatPattern =
            new Regex(@"^\d+_\d+\.dat$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly string _originPath;
        private readonly string _destinationPath;

        // Per-channel debounce: reset 500 ms on every rapid write burst.
        private readonly ConcurrentDictionary<string, Timer> _debounce = new(StringComparer.OrdinalIgnoreCase);

        // Channels currently being processed; TryAdd returns false → skip.
        private readonly ConcurrentDictionary<string, byte> _inProgress = new(StringComparer.OrdinalIgnoreCase);

        private readonly UpdateChannelController _updateChannel = new();
        private readonly InsertDataLoggerController _insertDataLogger = new();
        private readonly InsertIndexLoggerController _insertIndexLogger = new();
        private readonly UpdateIndexChannelController _updateIndexChannel = new();
        private readonly GetChannelAction _getChannel = new();
        private readonly WriteLogAction _log = new();
        // Field reference keeps FileSystemWatcher alive; local variable would be GC-collected.
        private FileSystemWatcher _watcher;

        public FileWatcherController()
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            Settings settings = config.GetRequiredSection("Settings").Get<Settings>();
            _originPath = settings.OriginPath;
            _destinationPath = settings.DestinationPath;
        }

        public void Start()
        {
            _watcher = new FileSystemWatcher(_originPath)
            {
                Filter = "*.dat",
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName,
                IncludeSubdirectories = false,
                EnableRaisingEvents = true
            };

            _watcher.Changed += OnFileEvent;
            _watcher.Created += OnFileEvent;
            _watcher.Renamed += OnFileRenamed;

            Console.WriteLine($"[FileWatcher] started — watching {_originPath}");
        }

        // ── event handler ────────────────────────────────────────────────────────

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            // PMAC writes TMP*.dat then renames to NNNN_NN.dat — catch the final rename.
            string fileName = Path.GetFileName(e.FullPath);
            Console.WriteLine($"[FileWatcher] event: Renamed {Path.GetFileName(e.OldFullPath)} → {fileName}");
            if (!DatPattern.IsMatch(fileName)) return;

            string channelId = Path.GetFileNameWithoutExtension(e.FullPath);
            _debounce.AddOrUpdate(
                channelId,
                id => new Timer(_ => FireDebounce(id), null, 500, Timeout.Infinite),
                (id, existing) => { existing.Change(500, Timeout.Infinite); return existing; }
            );
        }

        private void OnFileEvent(object sender, FileSystemEventArgs e)
        {
            string fileName = Path.GetFileName(e.FullPath);
            Console.WriteLine($"[FileWatcher] event: {e.ChangeType} {fileName}");
            if (!DatPattern.IsMatch(fileName)) return;

            string channelId = Path.GetFileNameWithoutExtension(e.FullPath);

            // Reset (or create) debounce timer; fire 500 ms after last event for this channel.
            _debounce.AddOrUpdate(
                channelId,
                id => new Timer(_ => FireDebounce(id), null, 500, Timeout.Infinite),
                (id, existing) => { existing.Change(500, Timeout.Infinite); return existing; }
            );
        }

        private void FireDebounce(string channelId)
        {
            if (_debounce.TryRemove(channelId, out Timer t))
                t.Dispose();

            // Skip if already processing this channel — the running task holds the current snapshot.
            if (!_inProgress.TryAdd(channelId, 0))
            {
                Console.WriteLine($"[FileWatcher] skip (in-progress): {channelId}.dat");
                return;
            }

            Console.WriteLine($"[FileWatcher] fire immediate: {channelId}.dat");
            _ = Task.Run(() => ProcessChannelAsync(channelId));
        }

        // ── per-channel processing ────────────────────────────────────────────────

        private async Task ProcessChannelAsync(string fileChannelId)
        {
            try
            {
                // Resolve DB channelId: try fileChannelId first, fallback to alt (strip leading zero from suffix).
                string dbChannelId = await ResolveDbChannelId(fileChannelId);
                if (dbChannelId == null)
                {
                    Console.WriteLine($"[FileWatcher] skip (not in DB): {fileChannelId}.dat");
                    return;
                }

                string tag = dbChannelId != fileChannelId ? $"{fileChannelId}→{dbChannelId}" : fileChannelId;
                Console.WriteLine($"[{tag}] start");

                Console.WriteLine($"[{tag}] copy .dat");
                CopySingleDatFile(fileChannelId, dbChannelId);

                Console.WriteLine($"[{tag}] copy .IIF");
                CopySingleIndexFile(fileChannelId, dbChannelId);

                Console.WriteLine($"[{tag}] UpdateChannel");
                try { await _updateChannel.UpdateChannel(dbChannelId); }
                catch (Exception ex) { await _log.WriteErrorLog($"[Watcher] UpdateChannel {dbChannelId}: {ex.Message}"); }

                Console.WriteLine($"[{tag}] InsertDataLogger");
                try { await _insertDataLogger.InsertDataLogger(dbChannelId); }
                catch (Exception ex) { await _log.WriteErrorLog($"[Watcher] InsertDataLogger {dbChannelId}: {ex.Message}"); }

                Console.WriteLine($"[{tag}] InsertIndexLogger");
                try
                {
                    await _insertIndexLogger.InsertIndexLogger(dbChannelId);
                    Console.WriteLine($"[{tag}] UpdateIndexChannel");
                    await _updateIndexChannel.UpdateIndexChanel(dbChannelId);
                }
                catch (Exception ex) { await _log.WriteErrorLog($"[Watcher] IndexLogger {dbChannelId}: {ex.Message}"); }

                Console.WriteLine($"[{tag}] done");
            }
            finally
            {
                _inProgress.TryRemove(fileChannelId, out _);
            }
        }

        // Returns matched DB channelId, or null if channel not found in DB.
        private async Task<string> ResolveDbChannelId(string fileChannelId)
        {
            if (await _getChannel.ChannelExistsAsync(fileChannelId))
                return fileChannelId;

            string alt = AltChannelId(fileChannelId);
            if (alt != null && alt != fileChannelId && await _getChannel.ChannelExistsAsync(alt))
                return alt;

            return null;
        }

        // "0001_01" → "0001_1"  (remove leading zeros from the part after last '_')
        private static string AltChannelId(string channelId)
        {
            int idx = channelId.LastIndexOf('_');
            if (idx < 0) return null;

            string prefix = channelId[..idx];
            string suffix = channelId[(idx + 1)..].TrimStart('0');
            if (suffix.Length == 0) suffix = "0";

            return prefix + "_" + suffix;
        }

        // ── file copy helpers ─────────────────────────────────────────────────────

        // srcChannelId = actual filename on disk; dstChannelId = name used in DestinationPath (may differ on fallback).
        private void CopySingleDatFile(string srcChannelId, string dstChannelId)
        {
            string src = Path.Combine(_originPath, srcChannelId + ".dat");
            if (!File.Exists(src)) return;

            if (!Directory.Exists(_destinationPath))
                Directory.CreateDirectory(_destinationPath);

            File.Copy(src, Path.Combine(_destinationPath, dstChannelId + ".dat"), overwrite: true);
        }

        private void CopySingleIndexFile(string srcChannelId, string dstChannelId)
        {
            string src = Path.Combine(_originPath, "index", srcChannelId + ".IIF");
            if (!File.Exists(src)) return;

            string dstDir = Path.Combine(_destinationPath, "index");
            if (!Directory.Exists(dstDir))
                Directory.CreateDirectory(dstDir);

            File.Copy(src, Path.Combine(dstDir, dstChannelId + ".IIF"), overwrite: true);
        }
    }
}
