using DTO.DTOs.Events;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Response
{
    public class PaginationActivityLogDTO
    {
        public List<UserActivityLogDTO> ActivityLogs { get; set; }  // The events to be displayed
        public int TotalCount { get; set; }  // Total number of events
        public int PageNumber { get; set; }  // Current page number
        public int PageSize { get; set; }    // Number of events per page (10 or 20)
        public int TotalPages { get; set; }  // Total number of pages
    }
}
