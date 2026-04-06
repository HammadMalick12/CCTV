using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Response
{
    public class CamerasStatusCountResponseDTO
    {
        public int OnlineCamerasCount { get; set; }
        public int OfflineCamerasCount { get; set; }
    }
}
