using Ipmac_dotNET.Action;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Controller
{
    public class UpdateIndexChannelController
    {
        public async Task UpdateIndexChanel(string channelid)
        {
            UpdateChannelConfigAction updateChannelConfigAction = new UpdateChannelConfigAction();
            GetLastValueAction getLastValueAction = new GetLastValueAction();
            WriteLogAction writeLogAction = new WriteLogAction();

            try
            {
                DataLoggerModel value = await getLastValueAction.GetLastValueIndexLogger(channelid);

                int nRows = await updateChannelConfigAction.UpdateIndexValueAction(channelid, value);

                if (nRows > 0)
                {
                    await writeLogAction.WriteRunLog($"update index data channel {channelid} at {DateTime.Now.ToString()}");
                }
            }
            catch (Exception ex)
            {
               await  writeLogAction.WriteErrorLog(ex.Message);
            }
        }
    }
}
