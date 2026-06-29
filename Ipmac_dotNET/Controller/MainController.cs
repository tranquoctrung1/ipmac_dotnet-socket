using Ipmac_dotNET.Action;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Controller
{
    public class MainController
    {
        private Timer _timer = null;
        private readonly GetSiteAction _getSiteAction = new();
        private readonly InsertDataComplexController _insertDataComplexController = new();
        private readonly WriteLogAction _writeLogAction = new();
        // 0 = idle, 1 = running; prevents overlapping timer callbacks
        private int _running = 0;

        public void main()
        {
            _timer = new Timer(TimerCallBack, null, 0, 1000 * 60 * 5);
            Console.ReadLine();
        }

        private void TimerCallBack(object e)
        {
            if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
                return;

            // Dedicated thread so sync-blocking DB calls inside InsertDataComplex do not
            // compete with the FileWatcher's ConsumeLoop for ThreadPool threads.
            _ = Task.Factory.StartNew(RunAsync, CancellationToken.None,
                    TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        private async Task RunAsync()
        {
            try
            {
                Console.WriteLine($"[DataComplex] start {DateTime.Now:HH:mm:ss}");

                List<SiteModel> sites = await _getSiteAction.GetSite();
                Console.WriteLine($"[DataComplex] {sites.Count} site(s)");

                // Sequential — InsertDataComplex uses sync-blocking DB calls; running in parallel
                // saturates the ThreadPool and starves the FileWatcher's ConsumeLoop.
                foreach (SiteModel site in sites)
                {
                    Console.WriteLine($"[DataComplex] [{site.LoggerId}] InsertDataComplex...");
                    try
                    {
                        await _insertDataComplexController.InsertDataComplex(site.LoggerId);
                        Console.WriteLine($"[DataComplex] [{site.LoggerId}] done");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DataComplex] [{site.LoggerId}] ERROR: {ex.Message}");
                        await _writeLogAction.WriteErrorLog(ex.Message);
                    }
                }

                Console.WriteLine($"[DataComplex] all done {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                await _writeLogAction.WriteErrorLog(ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _running, 0);
            }
        }
    }
}
