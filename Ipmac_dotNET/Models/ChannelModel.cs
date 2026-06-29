using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Models
{
    public  class ChannelModel
    {
        public string ChannelId { get; set; }
        public string LoggerId { get; set; }
        public string ChannelName { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public bool ? Pressure1 { get; set; }
        public bool ? Pressure2 { get; set; }
        public bool ? ForwardFlow { get; set; }
        public bool ? ReverseFlow { get; set; }
        public DateTime? TimeStamp { get; set; }
        public double? LastValue { get; set; }
        public DateTime? IndexTimeStamp { get; set; }
        public double? LastIndex { get; set; }
        public string GroupChannel { get; set; }
        public bool ? DisplayOnLabel { get; set; }
        public bool ? ChannelOther { get; set; }
        public double? basemin { get; set; }
        public double? basemax { get; set; }
        public bool? DisplayOnGraph { get; set; }
        public double? Baseline { get; set; }   
        public bool? StatusViewAlarm { get; set; }
        public double? Offset { get; set; }
        public double? HeightWater { get; set; }
        public double? FlowWarning { get; set; }
    }
}
