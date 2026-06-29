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
    public class InsertDataComplexController
    {
        public async Task InsertDataComplex(string loggerid)
        {
            InsertDataComplexAction insertDataComplexAction = new InsertDataComplexAction();
            GetComplexDataAction getComplexDataAction = new GetComplexDataAction();
            WriteLogAction writeLogAction = new WriteLogAction();

            try
            {
                List<DataComplexModel> list = await getComplexDataAction.GetDataComplex(loggerid);

                if (list.Count > 0)
                {
                    int nRows = 0;
                    int failedBatches = 0;
                    // each row uses 15 SqlParameter; SQL Server caps ~2100 params/query, so keep
                    // batch size well under that (100 * 15 = 1500)
                    const int batchSize = 100;

                    int total = (int)Math.Ceiling(list.Count / (double)batchSize);

                    Connect connect = new Connect();
                    connect.Connected();

                    try
                    {
                        for (int i = 0; i < total; i++)
                        {
                            int start = i * batchSize;
                            int count = Math.Min(batchSize, list.Count - start);
                            List<DataComplexModel> temp = list.GetRange(start, count);

                            try
                            {
                                nRows += insertDataComplexAction.InsertDataComplex(connect, temp);
                            }
                            catch (Exception ex)
                            {
                                failedBatches++;
                                await writeLogAction.WriteErrorLog($"insert t_Data_Complexes loggerid: {loggerid} batch {i} (rows {start}-{start + count - 1}) failed: {ex}");
                            }
                        }
                    }
                    finally
                    {
                        connect.DisConnected();
                    }

                    if (nRows > 0)
                    {
                        await writeLogAction.WriteRunLog($"insert t_Data_Complexes loggerid: {loggerid} by: {nRows} at {DateTime.Now.ToString()}");
                    }

                    if (failedBatches > 0)
                    {
                        await writeLogAction.WriteErrorLog($"insert t_Data_Complexes loggerid: {loggerid}: {failedBatches}/{total} batches failed");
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
