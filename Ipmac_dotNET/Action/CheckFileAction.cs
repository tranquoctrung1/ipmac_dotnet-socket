using Ipmac_dotNET.ConfigClass;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class CheckFileAction
    {
        string DestinationPathIndexFile { get; set; }
        string DestinationPathDatFile { get; set; }
        
        
        public CheckFileAction()
        {
            IConfiguration config = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json")
               .AddEnvironmentVariables()
               .Build();

            Settings settings = config.GetRequiredSection("Settings").Get<Settings>();

            DestinationPathIndexFile = Path.Combine(settings.DestinationPath, "index");
            DestinationPathDatFile = settings.DestinationPath;
        }

        public async Task <bool> CheckIndexFileExist(string channelid)
        {
            bool check = false;

            try
            {
                if(File.Exists(Path.Combine(DestinationPathIndexFile, channelid + ".IIF")))
                {
                    check = true;
                }
                else
                {
                    check = false;
                }
            }
            catch(Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }

            return check;
        }

        public async Task <bool> CheckDatFileExists(string channelid)
        {
            bool check = false;

            try
            {
                if (File.Exists(Path.Combine(DestinationPathDatFile, channelid + ".dat")))
                {
                    check = true;
                }
                else
                {
                    check = false;
                }
            }
            catch (Exception ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

               await writeLogAction.WriteErrorLog(ex.Message);
            }

            return check;
        }
    }
}
