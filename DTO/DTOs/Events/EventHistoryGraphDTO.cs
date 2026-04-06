using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Events
{
    public class EventHistoryGraphDTO
    {
        public string DayOfWeek { get; set; }
        public int EventCount { get; set; }
        public string EventType { get; set; }
    }
}
