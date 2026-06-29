using Ipmac_dotNET.Action;
using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Controller
{
    public class InsertIndexLoggerController
    {
        public async Task InsertIndexLogger(string channelid)
        {
            GetDataIndexLoggerAction getDataIndexLoggerAction = new GetDataIndexLoggerAction();
            InsertDataLoggerAction insertDataLoggerAction = new InsertDataLoggerAction();
            WriteLogAction writeLogAction = new WriteLogAction();

            try
            {
                List<DataLoggerModel> list = await getDataIndexLoggerAction.GetDataIndexLogger(channelid);

                if (list.Count > 0)
                {
                    int nRows = 0;
                    int failedBatches = 0;
                    const int batchSize = 1000;

                    int total = (int)Math.Ceiling(list.Count / (double)batchSize);

                    // one connection reused for every batch instead of reconnecting per batch
                    Connect connect = new Connect();
                    connect.Connected();

                    try
                    {
                        for (int i = 0; i < total; i++)
                        {
                            int start = i * batchSize;
                            int count = Math.Min(batchSize, list.Count - start);
                            List<DataLoggerModel> temp = list.GetRange(start, count);

                            try
                            {
                                nRows += insertDataLoggerAction.InsertIndexLogger(connect, temp, channelid);
                            }
                            catch (Exception ex)
                            {
                                failedBatches++;
                                await writeLogAction.WriteErrorLog($"insert t_Index_Logger_{channelid} batch {i} (rows {start}-{start + count - 1}) failed: {ex}");
                            }
                        }
                    }
                    finally
                    {
                        connect.DisConnected();
                    }

                    if (nRows > 0)
                    {
                        await writeLogAction.WriteRunLog($"insert t_Index_Logger_{channelid} by: {nRows} at {DateTime.Now.ToString()}");
                    }

                    if (failedBatches > 0)
                    {
                        await writeLogAction.WriteErrorLog($"insert t_Index_Logger_{channelid}: {failedBatches}/{total} batches failed");
                    }
                }
            }
            catch (Exception ex)
            {
                await writeLogAction.WriteErrorLog(ex.Message);
            }
        }
    }
}
