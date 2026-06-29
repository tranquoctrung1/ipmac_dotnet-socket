using Ipmac_dotNET.Controller;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class GetComplexDataAction
    {
        public async Task<List<DataComplexModel>> GetDataComplex(string  loggerid)
        {
            List<DataComplexModel> list = new List<DataComplexModel>();

            GetTimeStampDataComplexAction getTimeStampDataComplexAction = new GetTimeStampDataComplexAction();
            GetChannelAction getChannelAction = new GetChannelAction();
            GetValueAction getValueAction = new GetValueAction();
            PMACController pmac = new PMACController();
            GetTimeStampDataLoggerAction getTimeStampDataLoggerAction = new GetTimeStampDataLoggerAction();

            try
            {
                DateTime? currentTime = await getTimeStampDataComplexAction.GetCurrentTimeStampDataComplex(loggerid);
                DateTime? firstTime = null;
                DateTime? lastTime = null;

                // fetched once and reused below instead of re-querying the same channels per branch
                List<ChannelModel> channels = await getChannelAction.GetChannelByLoggerId(loggerid);

                if (!currentTime.HasValue)
                {
                    if (channels.Count > 0)
                    {
                        foreach (ChannelModel channel in channels)
                        {
                            try
                            {
                                DateTime? time = await getTimeStampDataLoggerAction.GetFirstTimeStampDataLogger(channel.ChannelId);
                                DateTime? last = await getTimeStampDataLoggerAction.GetCurrentTimeStampDataLogger(channel.ChannelId);

                                if(time.HasValue && last.HasValue)
                                {
                                    firstTime = time;
                                    lastTime = last;
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                WriteLogAction writeLogAction = new WriteLogAction();
                                await writeLogAction.WriteErrorLog(ex.Message);
                            }
                        }
                    }

                }
                else
                {
                    if (channels.Count > 0)
                    {
                        foreach (ChannelModel channel in channels)
                        {
                            try
                            {
                                DateTime? last = await getTimeStampDataLoggerAction.GetCurrentTimeStampDataLogger(channel.ChannelId);

                                if(last.HasValue)
                                {
                                    firstTime = currentTime.Value;
                                    lastTime = last;
                                    break;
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


                if(firstTime.HasValue && lastTime.HasValue)
                {
                    double? forwardIndexComplex = null;
                    double? reverseIndexComplex = null;

                    if(channels.Count > 0)
                    {
                        double hours = lastTime.Value.Subtract(firstTime.Value).TotalHours;

                        if(hours >= 1)
                        {
                            for(int i = 1; i < hours - 1; i++)
                            {
                                DataComplexModel el = new DataComplexModel();

                                DateTime temp = new DateTime(firstTime.Value.Year, firstTime.Value.Month, firstTime.Value.Day, firstTime.Value.Hour, 0, 0).AddHours(i);

                                if(forwardIndexComplex == null || reverseIndexComplex == null)
                                {
                                    var indexComplex = await getValueAction.GetIndexValueComplex(loggerid, temp.AddHours(-1));

                                    if (forwardIndexComplex == null)
                                    {
                                        forwardIndexComplex = indexComplex.Item1;
                                    }
                                    if (reverseIndexComplex == null)
                                    {
                                        reverseIndexComplex = indexComplex.Item2;
                                    }
                                }

                                foreach (ChannelModel channel in channels)
                                {
                                    if (channel.Pressure1 == true)
                                    {
                                        el.LoggerId = channel.LoggerId;
                                        el.TimeStamp = temp;
                                        el.Pressure1 = await getValueAction.GetValue(channel.ChannelId, temp);
                                        el.MinPressure1 = await getValueAction.GetMinValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.MaxPressure1 = await getValueAction.GetMaxValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                    }
                                    if (channel.Pressure2 == true)
                                    {
                                        el.LoggerId = channel.LoggerId;
                                        el.TimeStamp = temp;
                                        el.Pressure2 = await getValueAction.GetValue(channel.ChannelId, temp);
                                        el.MinPressure2 = await getValueAction.GetMinValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.MaxPressure2 = await getValueAction.GetMaxValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                    }
                                    if (channel.ForwardFlow == true)
                                    {
                                        int interval =  pmac.Rate(channel.ChannelId);
                                        el.LoggerId = channel.LoggerId;
                                        el.TimeStamp = temp;
                                        el.ForwardFlow = await getValueAction.GetValue(channel.ChannelId, temp);
                                        el.MaxForwardFlow = await getValueAction.GetMaxValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.MinForwardFlow =  await getValueAction.GetMinValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.ForwardIndex = await  getValueAction.GetIndexValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1), interval) + forwardIndexComplex;
                                        forwardIndexComplex = el.ForwardIndex;
                                    }
                                    if (channel.ReverseFlow == true)
                                    {
                                        int interval = pmac.Rate(channel.ChannelId);
                                        el.LoggerId = channel.LoggerId;
                                        el.TimeStamp = temp;
                                        el.ReverseFlow = await getValueAction.GetValue(channel.ChannelId, temp);
                                        el.MaxReverseFlow = await getValueAction.GetMaxValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.MinReverseFlow = await getValueAction.GetMinValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1));
                                        el.ReverseIndex = await getValueAction.GetIndexValue(channel.ChannelId, temp, temp.AddHours(1).AddSeconds(-1), interval) + reverseIndexComplex;
                                        reverseIndexComplex = el.ReverseIndex;
                                    }
                                }

                                list.Add(el);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();
                await writeLogAction.WriteErrorLog(ex.Message);
            }

            return list;
        }
    }
}
