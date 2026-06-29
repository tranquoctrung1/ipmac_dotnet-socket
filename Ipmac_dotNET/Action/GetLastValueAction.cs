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
    public class GetLastValueAction
    {
        public async  Task<DataLoggerModel> GetLastValueDataLogger(string channelid)
        {
            DataLoggerModel el = new DataLoggerModel();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select top(1) TimeStamp, Value from t_Data_Logger_{channelid} order by TimeStamp desc";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if(reader.HasRows)
                {
                    while(reader.Read())
                    {
                        try
                        {
                            el.TimeStamp = DateTime.Parse(reader["TimeStamp"].ToString());
                        }
                        catch(Exception ex)
                        {
                            el.TimeStamp = null;
                        }

                        try
                        {
                            el.Value = double.Parse(reader["Value"].ToString());
                        }
                        catch(Exception ex )
                        {
                            el.Value = null;
                        }
                    }
                }
            }
            catch(SqlException ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();
                await writeLogAction.WriteErrorLog(ex.ToString());
            }
            finally
            {
                reader?.Close();
                connect.DisConnected();
            }

            return el;
        }

        public async Task<DataLoggerModel> GetLastValueIndexLogger(string channelid)
        {
            DataLoggerModel el = new DataLoggerModel();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select top(1) TimeStamp, Value from t_Index_Logger_{channelid} order by TimeStamp desc";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        try
                        {
                            el.TimeStamp = DateTime.Parse(reader["TimeStamp"].ToString());
                        }
                        catch (Exception ex)
                        {
                            el.TimeStamp = null;
                        }

                        try
                        {
                            el.Value = double.Parse(reader["Value"].ToString());
                        }
                        catch (Exception ex)
                        {
                            el.Value = null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();
                await writeLogAction.WriteErrorLog(ex.ToString());
            }
            finally
            {
                reader?.Close();
                connect.DisConnected();
            }

            return el;
        }
    }
}
