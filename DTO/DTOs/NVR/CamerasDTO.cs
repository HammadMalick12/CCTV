using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.NVR
{
    public class CamerasDTO
    {
        public string CameraId { get; set; }
        public string CameraName { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public DateTime TimeStamp { get; set; }
        public DateTime LastOnline { get; set; }
        public string Type { get; set; }
    }
}
