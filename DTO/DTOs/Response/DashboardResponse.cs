using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Response
{
    public class DashboardResponse
    {
        public int ActiveUsers { get; set; }
        public int InActiveUsers { get; set; }
        public int AlertCount { get; set; }
        public int EventCount { get; set; }
        public int Days {  get; set; }
    }
}
