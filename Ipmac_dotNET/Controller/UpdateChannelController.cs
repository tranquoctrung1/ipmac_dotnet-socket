using Ipmac_dotNET.Action;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Controller
{
    public  class UpdateChannelController
    {
        public async Task UpdateChannel(string channelid)
        {
            UpdateChannelConfigAction updateChannelConfigAction = new UpdateChannelConfigAction();
            GetLastValueAction getLastValueAction = new GetLastValueAction();
            PMACController pmac = new PMACController();

            try
            {
                //DataLoggerModel value = await getLastValueAction.GetLastValueDataLogger(channelid);

                DataLoggerModel value = new DataLoggerModel();
                value.TimeStamp = pmac.Ltime(channelid);
                if(value.TimeStamp.HasValue)
                {
                    value.Value = pmac.GetValue(channelid, value.TimeStamp.Value);
                    if(value.Value.HasValue)
                    {
                        int nRows = await updateChannelConfigAction.UpdateValueAction(channelid, value);

                        if (nRows > 0)
                        {
                            WriteLogAction writeLogAction = new WriteLogAction();

                            await writeLogAction.WriteRunLog($"update data channel {channelid} at {DateTime.Now.ToString()}");
                        }
                    }
                }
                
            }
            catch(Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }
        }
    }
}
