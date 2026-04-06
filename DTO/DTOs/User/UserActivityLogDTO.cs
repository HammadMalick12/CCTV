using Dapper.Contrib.Extensions;
using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.User
{
    public class UserActivityLogDTO : BaseDTO
    {
        public long ActivityLogId { get; set; }
        public long EntityId { get; set; }
        public string EntityName { get; set; }
        public string Area { get; set; }
        public string Activity { get; set; }
        public string Details { get; set; }
    }

    public static class UserActivityLogSortMap
    {
        public static string GetSortClause(string propertyName, string sortOrder)
        {
            Dictionary<string, string> _propertyMappings = new Dictionary<string, string>
        {
            { "activityLogId", "activity_log_id" },
            { "entityId", "entity_id" },
            { "area", "area" },
            { "activity", "activity" },
            { "details", "details" },
            { "createDate", "create_date" },
        };

            string orderDirection = sortOrder?.ToLower() switch
            {
                "descend" => "DESC",
                "desc" => "DESC",
                "ascend" => "ASC",
                "asc" => "ASC",
                _ => "DESC"
            };

            if (_propertyMappings.TryGetValue(propertyName, out string sortColumn))
            {
                return $"ORDER BY {sortColumn} {orderDirection}";
            }

            return "ORDER BY create_date DESC";
        }
    }

}
