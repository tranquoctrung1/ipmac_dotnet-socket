using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class InsertDataLoggerAction
    {
        // channelid is concatenated directly into the table name (can't be parameterized),
        // so it must be restricted to safe identifier characters to avoid SQL injection.
        private static readonly Regex SafeChannelId = new Regex("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

        private static void EnsureSafeChannelId(string channelid)
        {
            if (string.IsNullOrEmpty(channelid) || !SafeChannelId.IsMatch(channelid))
            {
                throw new ArgumentException($"Invalid channelid: '{channelid}'");
            }
        }

        private static (string sqlQuery, SqlParameter[] parameters) BuildInsertQuery(string tableName, List<DataLoggerModel> list)
        {
            StringBuilder sqlQuery = new StringBuilder($"insert into {tableName} values");
            List<SqlParameter> parameters = new List<SqlParameter>();

            for (int i = 0; i < list.Count; i++)
            {
                string tsParam = $"@ts{i}";
                string valParam = $"@val{i}";

                sqlQuery.Append(i == 0 ? "(" : ",(");
                sqlQuery.Append($"{tsParam}, {valParam})");

                parameters.Add(new SqlParameter(tsParam, System.Data.SqlDbType.DateTime)
                {
                    Value = (object)list[i].TimeStamp ?? DBNull.Value
                });
                parameters.Add(new SqlParameter(valParam, System.Data.SqlDbType.Float)
                {
                    Value = (object)list[i].Value ?? DBNull.Value
                });
            }

            return (sqlQuery.ToString(), parameters.ToArray());
        }

        // connect is opened/closed once by the caller and reused across batches —
        // avoids reconnecting per batch when inserting large lists in chunks.
        public int InsertDataLogger(Connect connect, List<DataLoggerModel> list, string channelid)
        {
            EnsureSafeChannelId(channelid);

            (string sqlQuery, SqlParameter[] parameters) = BuildInsertQuery($"t_Data_Logger_{channelid}", list);

            return connect.ExcuteNonQuery(sqlQuery, parameters);
        }

        public int InsertIndexLogger(Connect connect, List<DataLoggerModel> list, string channelid)
        {
            EnsureSafeChannelId(channelid);

            (string sqlQuery, SqlParameter[] parameters) = BuildInsertQuery($"t_Index_Logger_{channelid}", list);

            return connect.ExcuteNonQuery(sqlQuery, parameters);
        }
    }
}
