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
        private GetSiteAction getSiteAction = null;
        private GetChannelAction getChannelAction = null;
        private CopyFileAction copyFileAction = null;
        private UpdateChannelController updateChannelController = null;
        private UpdateIndexChannelController updateIndexChannelController = null;
        private InsertDataLoggerController insertDataLoggerController = null;
        private InsertIndexLoggerController insertIndexLoggerController = null;
        private InsertDataComplexController insertDataComplexController = null;
        private WriteLogAction writeLogAction = null;
        private PMACController pmac = new PMACController();

        // max 20 channel tasks run concurrently across all sites
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(20, 20);
        // 0 = idle, 1 = running; prevents overlapping timer callbacks
        private int _running = 0;

        public void main()
        {
            _timer = new Timer(TimerCallBack, null, 0, 1000 * 60 * 3);
            Console.ReadLine();
        }

        private async void TimerCallBack(Object e)
        {
            if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
                return;

            try
            {
                Console.WriteLine("In TimerCallBack: " + DateTime.Now.ToString());

                copyFileAction.CopyFile();

                List<SiteModel> sites = await getSiteAction.GetSite();

                var siteTasks = sites.Select(async site =>
                {
                    Console.WriteLine(site.SiteId + " / " + site.LoggerId);
                    try
                    {
                        List<ChannelModel> channels = await getChannelAction.GetChannelByLoggerId(site.LoggerId);

                        var channelTasks = channels.Select(async channel =>
                        {
                            await _semaphore.WaitAsync();
                            try
                            {
                                DateTime? lastTimePmac = pmac.Ltime(channel.ChannelId);
                                if (lastTimePmac.HasValue && lastTimePmac.Value > DateTime.Now)
                                    return;

                                try { await updateChannelController.UpdateChannel(channel.ChannelId); }
                                catch (Exception ex) { await writeLogAction.WriteErrorLog(ex.Message); }

                                try { await insertDataLoggerController.InsertDataLogger(channel.ChannelId); }
                                catch (Exception ex) { await writeLogAction.WriteErrorLog(ex.Message); }

                                try
                                {
                                    if (channel.ForwardFlow == true || channel.ReverseFlow == true)
                                    {
                                        await insertIndexLoggerController.InsertIndexLogger(channel.ChannelId);
                                        await updateIndexChannelController.UpdateIndexChanel(channel.ChannelId);
                                    }
                                }
                                catch (Exception ex) { await writeLogAction.WriteErrorLog(ex.Message); }
                            }
                            finally
                            {
                                _semaphore.Release();
                            }
                        }).ToList();

                        await Task.WhenAll(channelTasks);

                        try { await insertDataComplexController.InsertDataComplex(site.LoggerId); }
                        catch (Exception ex) { await writeLogAction.WriteErrorLog(ex.Message); }
                    }
                    catch (Exception ex)
                    {
                        await writeLogAction.WriteErrorLog(ex.Message);
                    }
                }).ToList();

                await Task.WhenAll(siteTasks);
            }
            finally
            {
                Interlocked.Exchange(ref _running, 0);
            }
        }

        public MainController()
        {
            this.getSiteAction = new GetSiteAction();
            this.getChannelAction = new GetChannelAction();
            this.copyFileAction = new CopyFileAction();
            this.updateIndexChannelController = new UpdateIndexChannelController();
            this.updateChannelController = new UpdateChannelController();
            this.insertDataLoggerController = new InsertDataLoggerController();
            this.insertIndexLoggerController = new InsertIndexLoggerController();
            this.insertDataComplexController = new InsertDataComplexController();
            this.writeLogAction = new WriteLogAction();
        }
    }
}
