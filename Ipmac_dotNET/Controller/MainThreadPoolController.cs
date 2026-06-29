using Ipmac_dotNET.Action;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Controller
{
    public class MainThreadPoolController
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
        private int countSite = 0;
        private bool isAllowRun = true;

        public void main()
        {


            _timer = new Timer(TimerCallBack, null, 0, 60000);

            Console.ReadLine();
        }

        private async void TimerCallBack(Object e)
        {
            Console.WriteLine("In TimerCallBack: " + DateTime.Now.ToString());
            // copy file 

            copyFileAction.CopyFile();

            List<SiteModel> sites = await getSiteAction.GetSite();

            sites = sites.Where(el => (el.IsMultilog == false || el.IsMultilog == null) && el.DisplayGroup != "Quan Trac Gieng").ToList();

            foreach (SiteModel site in sites)
            {

                Console.WriteLine(site.SiteId + " / " + site.LoggerId);

                try
                {
                    List<ChannelModel> channels = await getChannelAction.GetChannelByLoggerId(site.LoggerId);

                    foreach(ChannelModel channel in channels)
                    {
                        try
                        {
                            ThreadPool.QueueUserWorkItem(async delegate
                            {
                                await updateChannelController.UpdateChannel(channel.ChannelId);
                            });
                        }
                        catch (Exception ex)
                        {
                            await writeLogAction.WriteErrorLog(ex.Message);
                        }
                        try
                        {

                            ThreadPool.QueueUserWorkItem(async delegate
                            {
                                if (channel.ForwardFlow == true || channel.ReverseFlow == true)
                                {
                                    await insertIndexLoggerController.InsertIndexLogger(channel.ChannelId);
                                    await updateIndexChannelController.UpdateIndexChanel(channel.ChannelId);
                                }
                            });
                        }
                        catch (Exception ex)
                        {
                            await writeLogAction.WriteErrorLog(ex.Message);
                        }
                        try
                        {

                            ThreadPool.QueueUserWorkItem(async delegate
                            {
                                await insertDataLoggerController.InsertDataLogger(channel.ChannelId);
                            });
                        }
                        catch (Exception ex)
                        {
                            await writeLogAction.WriteErrorLog(ex.Message);
                        }
                    }
                    try
                    {

                        ThreadPool.QueueUserWorkItem(async delegate
                        {
                            await insertDataComplexController.InsertDataComplex(site.LoggerId);

                        });
                    }
                    catch (Exception ex)
                    {
                        await writeLogAction.WriteErrorLog(ex.Message);
                    }
                
                }
                catch(Exception ex)
                {
                    await writeLogAction.WriteErrorLog(ex.Message);
                }
            }
        }

        public MainThreadPoolController()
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
            this.isAllowRun = true;
            this.countSite = 0;
        }
    }
}
