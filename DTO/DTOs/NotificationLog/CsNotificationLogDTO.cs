using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.NotificationLog
{
    public  class CsNotificationLogDTO:BaseDTO
    {
        public int NotificationId { get; set; }
        public string NotificationType { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public DateTime SentDate { get; set; }
        public string Error { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdateDate { get; set; }
        public long UpdatedBy { get; set; }
    }
    public static class CsNotificationLog
    {
        public static string GetSortClause(string propertyName, string sortOrder)
        {
            Dictionary<string, string> _propertyMappings = new Dictionary<string, string> {
                { "status","status"},
                 //{ "IsAlert","is_alert"},

             };
            if (_propertyMappings.ContainsKey(propertyName))
            {
                string sortColumn = _propertyMappings[propertyName];
                sortOrder = sortOrder == "descend" ? "desc" : "";
                return $"order by {sortColumn} {sortOrder}";
            }
            else
                return "order by create_date desc";
        }


    }
}
