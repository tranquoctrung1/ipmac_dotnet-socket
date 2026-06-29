using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class UpdateChannelConfigAction
    {
        // Serialize all UPDATEs to t_Channel_Configurations: without an index on ChannelId,
        // concurrent sessions scan the whole table and deadlock each other.
        // Remove this semaphore once the index exists:
        //   CREATE INDEX IX_t_Channel_Configurations_ChannelId ON t_Channel_Configurations (ChannelId)
        private static readonly SemaphoreSlim _updateSemaphore = new SemaphoreSlim(1, 1);

        public async Task<int> UpdateValueAction(string channelid, DataLoggerModel values)
        {
            int nRows = 0;

            if (values.TimeStamp != null)
            {
                Connect connect = new Connect();

                await _updateSemaphore.WaitAsync();
                try
                {
                    string sqlQuery = $"update t_Channel_Configurations WITH (ROWLOCK) set LastValue = '{values.Value}', TimeStamp = convert(nvarchar,'{values.TimeStamp.Value.Year}-{values.TimeStamp.Value.Month}-{values.TimeStamp.Value.Day} {values.TimeStamp.Value.Hour}:{values.TimeStamp.Value.Minute}:{values.TimeStamp.Value.Second}', 120) where ChannelId = '{channelid}'";

                    connect.Connected();

                    nRows = ExecuteWithDeadlockRetry(connect, sqlQuery);
                }
                catch (SqlException ex)
                {
                    WriteLogAction writeLogAction = new WriteLogAction();
                    await writeLogAction.WriteErrorLog(ex.ToString());
                }
                finally
                {
                    connect.DisConnected();
                    _updateSemaphore.Release();
                }
            }

            return nRows;
        }

        public async Task<int> UpdateIndexValueAction(string channelid, DataLoggerModel values)
        {
            int nRows = 0;

            if (values.TimeStamp != null)
            {
                Connect connect = new Connect();

                await _updateSemaphore.WaitAsync();
                try
                {
                    string sqlQuery = $"update t_Channel_Configurations WITH (ROWLOCK) set LastIndex = '{values.Value}', IndexTimeStamp = convert(nvarchar,'{values.TimeStamp.Value.Year}-{values.TimeStamp.Value.Month}-{values.TimeStamp.Value.Day} {values.TimeStamp.Value.Hour}:{values.TimeStamp.Value.Minute}:{values.TimeStamp.Value.Second}', 120) where ChannelId = '{channelid}'";

                    connect.Connected();

                    nRows = ExecuteWithDeadlockRetry(connect, sqlQuery);
                }
                catch (SqlException ex)
                {
                    WriteLogAction writeLogAction = new WriteLogAction();
                    await writeLogAction.WriteErrorLog(ex.ToString());
                }
                finally
                {
                    connect.DisConnected();
                    _updateSemaphore.Release();
                }
            }

            return nRows;
        }

        private static readonly Random _jitter = new Random();

        // Retry on deadlock victim (error 1205). Exponential backoff + jitter to break retry storms.
        private static int ExecuteWithDeadlockRetry(Connect connect, string sqlQuery, int maxRetries = 3)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return connect.ExcuteNonQuery(sqlQuery);
                }
                catch (SqlException ex) when (ex.Number == 1205 && attempt < maxRetries)
                {
                    int baseMs = 50 * (1 << (attempt - 1)); // 50, 100, 200 ...
                    int jitterMs = _jitter.Next(0, baseMs / 2 + 1);
                    Thread.Sleep(baseMs + jitterMs);
                }
            }
            return 0;
        }
    }
}
