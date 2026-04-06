using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Events
{
    public class CsEventsNotesDTO : BaseDTO
    {
        public long NoteId { get; set; }
        public long EventId { get; set; }
        public string EventNotes { get; set; }
        public bool IsNotificationEnable { get; set; }
        public string? EventType { get; set; }
        public string? EventLocation { get; set; }
        public string? EventDate { get; set; }



    }
}
