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
    public class GetValueAction
    {
        public async Task<double> GetValue(string channelid, DateTime time)
        {
            double value = 0;

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select Value from t_Data_Logger_{channelid} where TimeStamp = convert(nvarchar, '{time}', 120) ";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if(reader.HasRows)
                {
                    while(reader.Read())
                    {
                        try
                        {
                            value = double.Parse(reader["Value"].ToString());
                        }
                        catch(Exception ex)
                        {
                            value = 0;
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

            return value;
        }

        public async  Task<double> GetMinValue(string channelid, DateTime start, DateTime end)
        {
            double value = 0;

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select Min(value) as MinValue from t_Data_Logger_{channelid} where TimeStamp between convert(nvarchar, '{start}', 120)  and convert(nvarchar, '{end}', 120)";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        try
                        {
                            value = double.Parse(reader["MinValue"].ToString());
                        }
                        catch (Exception ex)
                        {
                            value = 0;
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

            return value;
        }

        public async Task<double> GetMaxValue(string channelid, DateTime start, DateTime end)
        {
            double value = 0;

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select Max(value) as MaxValue from t_Data_Logger_{channelid} where TimeStamp between convert(nvarchar, '{start}', 120)  and convert(nvarchar, '{end}', 120)";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        try
                        {
                            value = double.Parse(reader["MaxValue"].ToString());
                        }
                        catch (Exception ex)
                        {
                            value = 0;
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

            return value;
        }

        public async Task<double> GetIndexValue(string channelid, DateTime start, DateTime end, int? interval)
        {
            double total = 0;

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select Value from t_Data_Logger_{channelid} where TimeStamp between convert(nvarchar, '{start}', 120)  and convert(nvarchar, '{end}', 120)";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        double? value = null;

                        try
                        {
                            value = double.Parse(reader["Value"].ToString());

                            total += (value.Value * interval.Value) / 3600;
                        }
                        catch (Exception ex)
                        {
                            total += 0;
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

            return total;
        }

        public async Task<(double, double)> GetIndexValueComplex(string loggerid, DateTime time)
        {
            (double indexForward, double indexReverse) value = (0, 0);

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = $"select ForwardIndex, ReverseIndex from t_Data_Complexes where LoggerId = '{loggerid}' and TimeStamp = convert(nvarchar, '{time}', 120) ";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if(reader.HasRows)
                {
                    while(reader.Read())
                    {
                        try
                        {
                            value.indexForward = double.Parse(reader["ForwardIndex"].ToString());
                        }
                        catch(Exception ex)
                        {
                            value.indexForward = 0;
                        }
                        try
                        {
                            value.indexReverse = double.Parse(reader["ReverseIndex"].ToString());
                        }
                        catch(Exception ex)
                        {
                            value.indexReverse = 0;
                        }
                    }
                }
            }
            catch(SqlException ex)
            {

            }
            finally
            {
                reader?.Close();
                connect.DisConnected();
            }

            return value;
        }
    }
}
