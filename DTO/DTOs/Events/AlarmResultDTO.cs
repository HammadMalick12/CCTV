using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Events
{
    public class AlarmResultDTO : BaseDTO
    {
        public long EventResultId { get; set; }
        public long EventId { get; set; }
        public TargetAttrs? targetAttrs { get; set; }
        public List<EventFacesDTO>? Faces { get; set; }
    }

    public class TargetAttrs
    {
        public int DeviceChannel { get; set; }
        public string? DeviceName { get; set; }
        public DateTime FaceTime { get; set; }
        public string? BkgUrl { get; set; }
    }
}
