using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.ConfigClass
{
    public class Settings
    {
        public string DataSource { get; set; }
        public string UserID { get; set; }
        public string Password { get; set; }    
        public string InitialCatalog { get; set; }
        public string OriginPath { get; set; }
        public string DestinationPath { get; set; }
        public string LoggerId { get; set; }
    }
}
