using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Models
{
    public class DataComplexModel
    {
        public string LoggerId { get; set; }
        public DateTime? TimeStamp { get; set; }
        public double? ForwardFlow { get; set; }
        public double? ReverseFlow { get; set; }    
        public double? ForwardIndex { get; set; }
        public double? ReverseIndex { get; set; }
        public double? Pressure1 { get; set; }  
        public double? Pressure2 { get; set; }
        public double? MinForwardFlow { get; set; }
        public double? MaxForwardFlow { get; set; }
        public double? MinReverseFlow { get; set; }
        public double? MaxReverseFlow { get; set; }
        public double? MinPressure1 { get; set; }
        public double? MaxPressure1 { get; set; }   
        public double? MinPressure2 { get; set; }
        public double? MaxPressure2 { get; set; }

        public DataComplexModel()
        {
            LoggerId = "";
            TimeStamp = null;
            ForwardFlow = 0;
            ReverseFlow = 0;
            ForwardIndex = 0;
            ReverseIndex = 0;
            Pressure1 = 0;
            Pressure2 = 0;
            MinForwardFlow = 0;
            MaxForwardFlow = 0;
            MinReverseFlow = 0;
            MaxReverseFlow = 0;
            MinPressure1 = 0;
            MaxPressure2 = 0;
            MinPressure2 = 0;
            MaxPressure2 = 0;
        }

    }
}
