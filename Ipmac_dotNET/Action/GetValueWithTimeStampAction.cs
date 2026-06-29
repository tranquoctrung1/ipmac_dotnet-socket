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
    public class GetValueWithTimeStampAction
    {
        public async Task<DataLoggerModel> GetValueDataLoggerWithTimeStamp(string channelid, DateTime time)
        {
            DataLoggerModel el = new DataLoggerModel();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select TimeStamp, Value from t_Data_Logger_{channelid} where TimeStamp = '{time.Year}-{time.Month}-{time.Day} {time.Hour}:{time.Minute}:{time.Second}' order by TimeStamp desc";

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

        public async Task <List<DataLoggerModel>> GetValueDataLoggerWithBetweenTimeStamp(string channelid, DateTime time)
        {
            List<DataLoggerModel> list = new List<DataLoggerModel>();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select TimeStamp, Value from t_Data_Logger_{channelid} where TimeStamp > '{time.Year}-{time.Month}-{time.Day} {time.Hour}:{time.Minute}:{time.Second}' order by TimeStamp";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DataLoggerModel el = new DataLoggerModel();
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
                        list.Add(el);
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

            return list;
        }

        public async  Task<List<DataLoggerModel>> GetAllDataLogger(string channelid)
        {
            List<DataLoggerModel> list = new List<DataLoggerModel>();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select TimeStamp, Value from t_Data_Logger_{channelid} order by TimeStamp";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DataLoggerModel el = new DataLoggerModel();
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
                        list.Add(el);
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

            return list;
        }

        public async  Task<DataLoggerModel> GetValueIndexLoggerWithTimeStamp(string channelid, DateTime time)
        {
            DataLoggerModel el = new DataLoggerModel();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select TimeStamp, Value from t_Index_Logger_{channelid} where TimeStamp = '{time.Year}-{time.Month}-{time.Day} {time.Hour}:{time.Minute}:{time.Second}' order by TimeStamp desc";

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
