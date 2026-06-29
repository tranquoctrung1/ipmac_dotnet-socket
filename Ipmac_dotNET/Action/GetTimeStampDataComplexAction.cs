using Ipmac_dotNET.ConnectDB;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public  class GetTimeStampDataComplexAction
    {
        public async Task<DateTime?> GetCurrentTimeStampDataComplex(string loggerid)
        {
            DateTime? time = null;

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select top(1) TimeStamp from t_Data_Complexes where LoggerId = '{loggerid}' order by TimeStamp desc";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if(reader.HasRows)
                {
                    while(reader.Read())
                    {
                        try
                        {
                            time  = DateTime.Parse(reader["TimeStamp"].ToString());
                        }
                        catch(Exception ex)
                        {
                            time = null;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();
                await writeLogAction.WriteErrorLog(ex.ToString());
            }
            finally
            {
                reader?.Close();
                connect.DisConnected();
            }

            return time;
        }
    }
}
