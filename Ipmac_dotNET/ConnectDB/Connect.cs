using Ipmac_dotNET.ConfigClass;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.ConnectDB
{
    public class Connect
    {
        SqlConnectionStringBuilder connectionStringBuilder { get; set; }
        public SqlConnection sqlConnection { get; set; }
        public void Connected()
        {
            sqlConnection = new SqlConnection(connectionStringBuilder.ConnectionString);

            if (sqlConnection != null && sqlConnection.State == System.Data.ConnectionState.Closed)
            {
                sqlConnection.Open();
            }
        }

        public void DisConnected()
        {
            if (sqlConnection != null && sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public SqlDataReader Select(string sqlQuery)
        {
            SqlCommand command = new SqlCommand(sqlQuery, sqlConnection);
            SqlDataReader reader = command.ExecuteReader();
            command.CommandTimeout = 0;
            command.Dispose();

            return reader;
        }

        public SqlCommand ExcuteStoreProceduce(string sqlquery)
        {
            SqlCommand sqlCommand = new SqlCommand(sqlquery, sqlConnection);
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandTimeout = 0;
            sqlCommand.Clone();

            return sqlCommand;

        }

        public int ExcuteNonQuery(string sqlQuery)
        {
            using (SqlCommand command = new SqlCommand(sqlQuery, sqlConnection))
            {
                return command.ExecuteNonQuery();
            }
        }

        public int ExcuteNonQuery(string sqlQuery, SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sqlQuery, sqlConnection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }
                return command.ExecuteNonQuery();
            }
        }

        public Connect()
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            Settings settings = config.GetRequiredSection("Settings").Get<Settings>();

            connectionStringBuilder = new SqlConnectionStringBuilder();

            connectionStringBuilder.DataSource = settings.DataSource;
            connectionStringBuilder.UserID = settings.UserID;
            connectionStringBuilder.Password = settings.Password;
            connectionStringBuilder.InitialCatalog = settings.InitialCatalog;
        }
    }
}
