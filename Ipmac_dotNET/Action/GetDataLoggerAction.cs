using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Controller;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class GetDataLoggerAction
    {
        public async Task<List<DataLoggerModel>> GetDataLogger(string channelid)
        {
            List<DataLoggerModel> list = new List<DataLoggerModel>();
            GetTimeStampDataLoggerAction getTimeStampDataLoggerAction = new GetTimeStampDataLoggerAction();
            CheckFileAction checkFileAction = new CheckFileAction();
            PMACController pmacController = new PMACController();

            try
            {
                bool checkExistsFile = await checkFileAction.CheckDatFileExists(channelid);

                if (checkExistsFile)
                {
                    DateTime? currentTime = await getTimeStampDataLoggerAction.GetCurrentTimeStampDataLogger(channelid);
                    DateTime? currentTimePmac = pmacController.Ltime(channelid);
                    DateTime? firstTimePmac = pmacController.Ftime(channelid);

                    int interval = pmacController.Rate(channelid);

                    // there are datas

                    if (currentTime.HasValue)
                    {
                        // if the pmac buffer rolled over and currentTime predates the file's earliest
                        // remaining sample, that range is unrecoverable — start from firstTimePmac instead
                        // of looping from currentTime (old condition checking against firstTimePmac was
                        // unreachable since firstTimePmac <= currentTimePmac always).
                        DateTime startPoint = DateTime.Compare(currentTime.Value, firstTimePmac.Value) < 0
                            ? firstTimePmac.Value
                            : currentTime.Value;

                        if (DateTime.Compare(startPoint, currentTimePmac.Value) < 0)
                        {
                            DateTime? tempDateTime = startPoint.AddSeconds(interval);

                            for (; DateTime.Compare(tempDateTime.Value, currentTimePmac.Value) <= 0; tempDateTime = tempDateTime.Value.AddSeconds(interval))
                            {
                                DataLoggerModel el = new DataLoggerModel();

                                el.TimeStamp = tempDateTime.Value;
                                el.Value = pmacController.GetValue(channelid, tempDateTime.Value);

                                if (el.Value.HasValue)
                                {
                                    list.Add(el);
                                }
                            }
                        }
                    }
                    else
                    {
                        // there are not datas
                        currentTime = pmacController.Ltime(channelid);
                        if (firstTimePmac.HasValue)
                        {
                            for (; DateTime.Compare(firstTimePmac.Value, currentTimePmac.Value) <= 0; firstTimePmac = firstTimePmac.Value.AddSeconds(interval))
                            {
                                DataLoggerModel el = new DataLoggerModel();

                                el.TimeStamp = firstTimePmac.Value;
                                el.Value = pmacController.GetValue(channelid, firstTimePmac.Value);

                                if (el.Value != null && el.Value > -8888 && el.Value < 8888)
                                {
                                    list.Add(el);
                                }
                            }
                        }
                    }
                    
                }
            }
            catch(Exception ex)
            {
                WriteLogAction writeLogAction   = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }

            return list;
        }
    }
}
