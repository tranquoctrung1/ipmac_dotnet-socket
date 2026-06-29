using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class UpdateChannelConfigAction
    {
        public async Task<int> UpdateValueAction(string channelid, DataLoggerModel values)
        {
            int nRows = 0;

            if(values.TimeStamp != null)
            {
                Connect connect = new Connect();

                try
                {
                    string sqlQuery = $"update t_Channel_Configurations set LastValue = '{values.Value}', TimeStamp = convert(nvarchar,'{values.TimeStamp.Value.Year}-{values.TimeStamp.Value.Month}-{values.TimeStamp.Value.Day} {values.TimeStamp.Value.Hour}:{values.TimeStamp.Value.Minute}:{values.TimeStamp.Value.Second}', 120) where ChannelId = '{channelid}'";

                    connect.Connected();

                    nRows = connect.ExcuteNonQuery(sqlQuery);
                }
                catch (SqlException ex)
                {
                    WriteLogAction writeLogAction = new WriteLogAction();
                    await writeLogAction.WriteErrorLog(ex.ToString());
                }
                finally
                {
                    connect.DisConnected();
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

                try
                {
                    string sqlQuery = $"update t_Channel_Configurations set LastIndex = '{values.Value}', IndexTimeStamp = convert(nvarchar,'{values.TimeStamp.Value.Year}-{values.TimeStamp.Value.Month}-{values.TimeStamp.Value.Day} {values.TimeStamp.Value.Hour}:{values.TimeStamp.Value.Minute}:{values.TimeStamp.Value.Second}', 120) where ChannelId = '{channelid}'";

                    connect.Connected();

                    nRows = connect.ExcuteNonQuery(sqlQuery);
                }
                catch (SqlException ex)
                {
                    WriteLogAction writeLogAction = new WriteLogAction();
                    await writeLogAction.WriteErrorLog(ex.ToString());
                }
                finally
                {
                    connect.DisConnected();
                }
            }



            return nRows;
        }
    }
}
