using Ipmac_dotNET.ConfigClass;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Action
{
    public class CopyFileAction
    {
        string OriginPath { get; set; }
        string DestinationPath { get; set; }
        public CopyFileAction()
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            Settings settings = config.GetRequiredSection("Settings").Get<Settings>();

            OriginPath = settings.OriginPath;
            DestinationPath = settings.DestinationPath;

        }


        public async void CopyIndexFile()
        {
            try
            {
                if(!Directory.Exists(Path.Combine(DestinationPath, "index")))
                { 
                    Directory.CreateDirectory(Path.Combine(DestinationPath, "index"));
                }

                foreach(string file in Directory.GetFiles(Path.Combine(OriginPath, "index")))
                {
                    File.Copy(file, Path.Combine(Path.Combine(DestinationPath, "index"), Path.GetFileName(file)), true);
                }
            }
            catch(IOException ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }
        }

        public async void CopyDatFile()
        {
            try
            {
                if(!Directory.Exists(DestinationPath))
                {
                    Directory.CreateDirectory(DestinationPath);
                }
                
                foreach(string file in Directory.GetFiles(OriginPath))
                {
                    File.Copy(file, Path.Combine(DestinationPath, Path.GetFileName(file)), true);
                }
                
            }
            catch(IOException ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }
        }

        public async void CopyFile()
        {
            try
            {
                Thread threadCopyDatFile = new Thread(CopyDatFile);
                Thread threadCopyIndexFile = new Thread(CopyIndexFile);

                threadCopyDatFile.Start();
                threadCopyIndexFile.Start();
                threadCopyDatFile.Join();
                threadCopyIndexFile.Join(); 
            }
            catch(IOException ex)
            {
                WriteLogAction writeLogAction = new WriteLogAction();

                await writeLogAction.WriteErrorLog(ex.Message);
            }
        }
    }
}
