using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ipmac_dotNET.Models
{
    public class SiteModel
    {
        public string SiteId { get; set; }  
        public string SiteAliasName { get; set; }
        public string Location { get; set; } 
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }  
        public string DisplayGroup { get; set; }
        public byte? Zoom { get;set; }
        public string ConsumerId { get; set; }  
        public string LoggerId { get; set; }    
        public byte? StartDay { get;set;}
        public string Description { get; set; }
        public string MeterSerial { get; set; }
        public string TransmitterSerial { get; set; }
        public string LoggerSerial { get; set; }
        public DateTime? MeterDateChanged { get; set; }
        public DateTime? TransmitterDateChanged { get; set; }
        public DateTime? LoggerDateChanged { get; set; }

        public string Availability { get; set; }
        public string Status { get; set; }
        public string Staffs { get; set; }
        public int? LabelAnchorX { get; set; }
        public int? LabelAnchorY { get; set; }
        public double? LabelLat { get; set; }
        public double? LabelLon { get; set; }
        public string PipeSize { get; set; }
        public int? SetDelayTime { get; set; }
        public double? SetDiffValue { get; set; }
        public string DMAId { get; set; }
        public string DMAIdOut { get; set; }
        public double ? Baseline { get; set; }
        public double? DisplayOnGraph { get; set; }
        public string DMA_In { get; set; }
        public string DMA_Out { get; set; }
        public bool? IsMultilog { get; set; }
        public bool? Dis_FTP { get; set; }

    }
}
