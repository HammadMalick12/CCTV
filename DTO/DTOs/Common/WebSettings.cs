using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class WebSettings
    {
        public string BasePath { get; set; }
        public string websiteUrl { get; set; }
        public string DrivePath { get; set; }
        public int DriveFreeSpaceLimit { get; set; }
    }
}
