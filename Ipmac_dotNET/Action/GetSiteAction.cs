using Ipmac_dotNET.ConnectDB;
using Ipmac_dotNET.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class GetSiteAction
    {
        public async Task<List<SiteModel>> GetSite()
        {
            List<SiteModel> list = new List<SiteModel>();

            Connect connect = new Connect();
            SqlDataReader reader = null;

            try
            {
                string sqlQuery = "select * from t_Sites where LoggerId is not null";

                connect.Connected();

                reader = connect.Select(sqlQuery);

                if (reader.HasRows)
                {
                    // every row is the same SiteModel type, so the property list is identical —
                    // fetch it once instead of re-reflecting per row
                    PropertyInfo[] properties = typeof(SiteModel).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                    while (reader.Read())
                    {
                        SiteModel el = new SiteModel();

                        foreach (PropertyInfo pro in properties)
                        {

                            try
                            {
                                if (pro.PropertyType == typeof(string))
                                {
                                    pro.SetValue(el, reader[pro.Name].ToString(), null);
                                }
                                else if (pro.PropertyType == typeof(int) || pro.PropertyType == typeof(int?))
                                {
                                    pro.SetValue(el, int.Parse(reader[pro.Name].ToString()), null);
                                }
                                else if (pro.PropertyType == typeof(double) || pro.PropertyType == typeof(double?))
                                {
                                    pro.SetValue(el, double.Parse(reader[pro.Name].ToString()), null);
                                }
                                else if (pro.PropertyType == typeof(bool) || pro.PropertyType == typeof(bool?))
                                {
                                    pro.SetValue(el, bool.Parse(reader[pro.Name].ToString()), null);
                                }
                                else if (pro.PropertyType == typeof(byte) || pro.PropertyType == typeof(byte?))
                                {
                                    pro.SetValue(el, byte.Parse(reader[pro.Name].ToString()), null);
                                }
                                else if (pro.PropertyType == typeof(short) || pro.PropertyType == typeof(short?))
                                {
                                    pro.SetValue(el, short.Parse(reader[pro.Name].ToString()), null);
                                }
                                else if (pro.PropertyType == typeof(long) || pro.PropertyType == typeof(long?))
                                {
                                    pro.SetValue(el, long.Parse(reader[pro.Name].ToString()), null);
                                }
                                else
                                {
                                    pro.SetValue(el, reader[pro.Name].ToString(), null);
                                }
                            }
                            catch (Exception ex)
                            {
                                pro.SetValue(el, null, null);
                            }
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
    }
}
