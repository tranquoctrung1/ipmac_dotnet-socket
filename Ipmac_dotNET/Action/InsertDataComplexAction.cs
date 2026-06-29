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
    public class InsertDataComplexAction
    {
        private static (string sqlQuery, SqlParameter[] parameters) BuildInsertQuery(List<DataComplexModel> list)
        {
            StringBuilder sqlQuery = new StringBuilder("insert into t_Data_Complexes values");
            List<SqlParameter> parameters = new List<SqlParameter>();

            for (int i = 0; i < list.Count; i++)
            {
                DataComplexModel item = list[i];

                string[] names = new string[15];
                for (int n = 0; n < names.Length; n++)
                {
                    names[n] = $"@p{i}_{n}";
                }

                sqlQuery.Append(i == 0 ? "(" : ",(");
                sqlQuery.Append($"'{item.LoggerId}', {names[0]}, {names[1]}, {names[2]}, {names[3]}, {names[4]}, {names[5]}, {names[6]}, {names[7]}, {names[8]}, {names[9]}, {names[10]}, {names[11]}, {names[12]}, {names[13]}, {names[14]})");

                object[] values = new object[]
                {
                    (object)item.TimeStamp ?? DBNull.Value,
                    (object)item.ForwardFlow ?? DBNull.Value,
                    (object)item.ReverseFlow ?? DBNull.Value,
                    (object)item.ForwardIndex ?? DBNull.Value,
                    (object)item.ReverseIndex ?? DBNull.Value,
                    (object)item.Pressure1 ?? DBNull.Value,
                    (object)item.Pressure2 ?? DBNull.Value,
                    (object)item.MinForwardFlow ?? DBNull.Value,
                    (object)item.MaxForwardFlow ?? DBNull.Value,
                    (object)item.MinReverseFlow ?? DBNull.Value,
                    (object)item.MaxReverseFlow ?? DBNull.Value,
                    (object)item.MinPressure1 ?? DBNull.Value,
                    (object)item.MaxPressure1 ?? DBNull.Value,
                    (object)item.MinPressure2 ?? DBNull.Value,
                    (object)item.MaxPressure2 ?? DBNull.Value,
                };

                for (int n = 0; n < names.Length; n++)
                {
                    parameters.Add(new SqlParameter(names[n], values[n]));
                }
            }

            return (sqlQuery.ToString(), parameters.ToArray());
        }

        // connect is opened/closed once by the caller and reused across batches
        public int InsertDataComplex(Connect connect, List<DataComplexModel> list)
        {
            (string sqlQuery, SqlParameter[] parameters) = BuildInsertQuery(list);

            return connect.ExcuteNonQuery(sqlQuery, parameters);
        }
    }
}
