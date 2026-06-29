using Ipmac_dotNET.Controller;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class GetDataIndexLoggerAction
    {
        public async Task<List<DataLoggerModel>> GetDataIndexLogger(string channelid)
        {
            List<DataLoggerModel> list = new List<DataLoggerModel>();
            CheckFileAction checkFileAction = new CheckFileAction();
            GetTimeStampDataLoggerAction getTimeStampDataLoggerAction = new GetTimeStampDataLoggerAction();
            PMACController pmacController = new PMACController();
            GetValueWithTimeStampAction getValueWithTimeStampAction = new GetValueWithTimeStampAction();    

            try
            {
                bool checkFileExists =  await checkFileAction.CheckIndexFileExist(channelid);

                if (checkFileExists)
                {
                    DateTime? pmacfirstTime = pmacController.Ftime(channelid);
                    DateTime? pmacLastTime = pmacController.Ltime(channelid);

                    int interval = pmacController.Rate(channelid);
                    byte strategy = pmacController.Strategy(channelid);

                    if (strategy == 10)
                    {
                        DateTime lastTime = new DateTime();

                        DateTime? currentTime = await getTimeStampDataLoggerAction.GetCurrentTimeStampIndexLogger(channelid);

                        if (currentTime.HasValue)
                        {
                            if (pmacLastTime.HasValue)
                            {
                                // if the pmac buffer rolled over and currentTime predates pmacfirstTime,
                                // that range is unrecoverable — start from pmacfirstTime instead of
                                // currentTime (old else-if against pmacfirstTime was unreachable since
                                // pmacfirstTime <= pmacLastTime always).
                                DateTime startPoint = DateTime.Compare(currentTime.Value, pmacfirstTime.Value) < 0
                                    ? pmacfirstTime.Value
                                    : currentTime.Value;

                                if (DateTime.Compare(startPoint, pmacLastTime.Value) < 0)
                                {
                                    // drive off the timestamps already inserted into t_Data_Logger_ instead of
                                    // generating them by stepping +interval — fills index exactly at the
                                    // timestamps the data logger actually recorded for this cycle.
                                    List<DataLoggerModel> dataLoggerRows = await getValueWithTimeStampAction.GetValueDataLoggerWithBetweenTimeStamp(channelid, startPoint);

                                    foreach (DataLoggerModel row in dataLoggerRows)
                                    {
                                        if (!row.TimeStamp.HasValue || DateTime.Compare(row.TimeStamp.Value, pmacLastTime.Value) > 0)
                                        {
                                            continue;
                                        }

                                        lastTime = row.TimeStamp.Value;

                                        DateTime? time = pmacController.NextTimeIndex(channelid, lastTime);

                                        DataLoggerModel el = new DataLoggerModel();

                                        if(time.HasValue)
                                        {
                                            if(time.Value.Subtract(lastTime).TotalMinutes <= 4)
                                            {
                                                el.TimeStamp = lastTime;
                                                el.Value = pmacController.GetIndex(channelid, time.Value);
                                            }
                                            else
                                            {
                                                el.TimeStamp = lastTime;
                                                el.Value = pmacController.GetIndex(channelid, lastTime);
                                            }
                                        }
                                        else
                                        {
                                            el.TimeStamp = lastTime;
                                            el.Value = pmacController.GetIndex(channelid, lastTime);
                                        }

                                        if(!el.Value.HasValue || el.Value  == 0)
                                        {
                                            DateTime previousTime = el.TimeStamp.Value.AddSeconds(-interval);

                                            double? recordPreviousTime = null;

                                            if(list.Count > 0)
                                            {
                                                recordPreviousTime = list[list.Count - 1].Value;

                                            }
                                            else
                                            {
                                                recordPreviousTime = getValueWithTimeStampAction.GetValueIndexLoggerWithTimeStamp(channelid, previousTime).Result.Value;
                                            }

                                            if(recordPreviousTime.HasValue)
                                            {
                                                double? dataLogger = pmacController.GetValue(channelid, previousTime.AddSeconds(interval));

                                                if(dataLogger.HasValue)
                                                {
                                                    el.Value = recordPreviousTime + (dataLogger * interval / 3600);
                                                }
                                                else
                                                {
                                                    el.Value = recordPreviousTime;
                                                }
                                            }
                                        }

                                        list.Add(el);
                                    }

                                }
                            }
                        }
                        else
                        {
                            if(pmacLastTime.HasValue && pmacfirstTime.HasValue)
                            {
                                // same as the currentTime.HasValue branch above: drive off t_Data_Logger_
                                // timestamps instead of stepping +interval. Original loop started AT
                                // pmacfirstTime (inclusive), so query from 1 second before it since
                                // GetValueDataLoggerWithBetweenTimeStamp is exclusive (TimeStamp > time).
                                List<DataLoggerModel> dataLoggerRows = await getValueWithTimeStampAction.GetValueDataLoggerWithBetweenTimeStamp(channelid, pmacfirstTime.Value.AddSeconds(-1));

                                foreach (DataLoggerModel row in dataLoggerRows)
                                {
                                    if (!row.TimeStamp.HasValue || DateTime.Compare(row.TimeStamp.Value, pmacLastTime.Value) > 0)
                                    {
                                        continue;
                                    }

                                    lastTime = row.TimeStamp.Value;

                                    DateTime? time = pmacController.NextTimeIndex(channelid, lastTime);

                                    DataLoggerModel el = new DataLoggerModel();

                                    if(time.HasValue)
                                    {
                                        if(time.Value.Subtract(lastTime).TotalMinutes <= 4)
                                        {
                                            el.TimeStamp = lastTime;
                                            el.Value = pmacController.GetIndex(channelid, time.Value);
                                        }
                                        else
                                        {
                                            el.TimeStamp = lastTime;
                                            el.Value = pmacController.GetIndex(channelid, lastTime);
                                        }
                                    }
                                    else
                                    {
                                        el.TimeStamp = lastTime;
                                        el.Value = pmacController.GetIndex(channelid, lastTime);
                                    }

                                    if(!el.Value.HasValue)
                                    {
                                        DateTime previousTime = el.TimeStamp.Value;

                                        double? previousIndex = null;

                                        if(list.Count > 0)
                                        {
                                            previousIndex = list[list.Count - 1].Value;

                                            if(previousIndex.HasValue)
                                            {
                                                double? dataLogger = pmacController.GetValue(channelid, previousTime);
                                                if(dataLogger.HasValue)
                                                {
                                                    el.Value = previousIndex.Value + (dataLogger * interval / 3600);
                                                }
                                                else
                                                {
                                                    el.Value = previousIndex;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            previousIndex = pmacController.GetValue(channelid, previousTime);
                                            if(previousIndex.HasValue)
                                            {
                                                el.Value = previousIndex * interval / 3600;
                                            }
                                        }
                                    }

                                    if(el.TimeStamp.HasValue)
                                    {
                                        list.Add(el);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    DateTime? pmacfirstTime = pmacController.Ftime(channelid);
                    DateTime? pmacLastTime = pmacController.Ltime(channelid);

                    int interval = pmacController.Rate(channelid);
                    byte strategy = pmacController.Strategy(channelid);

                    DateTime? currentTime = await getTimeStampDataLoggerAction.GetCurrentTimeStampIndexLogger(channelid);

                    if(currentTime.HasValue)
                    {
                        if(pmacLastTime.HasValue)
                        {
                            if(pmacLastTime.Value > currentTime.Value)
                            {
                                double? lastIndexValue = getValueWithTimeStampAction.GetValueIndexLoggerWithTimeStamp(channelid, currentTime.Value).Result.Value;
                                
                                if(lastIndexValue.HasValue)
                                {
                                    List<DataLoggerModel> listDataLogger = await getValueWithTimeStampAction.GetValueDataLoggerWithBetweenTimeStamp(channelid, currentTime.Value);

                                    if(listDataLogger.Count > 0)
                                    {
                                        for(int i = 0; i < listDataLogger.Count; i++)
                                        {
                                            if(listDataLogger[i] != null && listDataLogger[i].TimeStamp.HasValue && listDataLogger[i].Value.HasValue)
                                            {
                                                lastIndexValue += (listDataLogger[i].Value * interval) / 3600;

                                                DataLoggerModel el = new DataLoggerModel();
                                                el.TimeStamp = listDataLogger[i].TimeStamp;
                                                el.Value = lastIndexValue;

                                                list.Add(el);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        List<DataLoggerModel> listDataLogger = await getValueWithTimeStampAction.GetAllDataLogger(channelid);

                        double? lastIndex = 0;

                        for(int i = 0; i < listDataLogger.Count; i++)
                        {
                            if (listDataLogger[i] != null && listDataLogger[i].TimeStamp.HasValue && listDataLogger[i].Value.HasValue)
                            {
                                lastIndex += (listDataLogger[i].Value * interval) / 3600;

                                DataLoggerModel el = new DataLoggerModel();

                                el.TimeStamp = listDataLogger[i].TimeStamp;
                                el.Value = lastIndex;

                                list.Add(el);
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();
                await writeLogAction.WriteErrorLog(ex.Message);
            }

            return list;
        }
    }
}
