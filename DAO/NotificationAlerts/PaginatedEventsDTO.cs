using DTO.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.NotificationAlerts
{
    public class PaginatedEventsDTO
    {
        public List<EventsDTO> Events { get; set; }  // The events to be displayed
        public int TotalCount { get; set; }  // Total number of events
        public int PageNumber { get; set; }  // Current page number
        public int PageSize { get; set; }    // Number of events per page (10 or 20)
        public int TotalPages { get; set; }  // Total number of pages
    }

}
