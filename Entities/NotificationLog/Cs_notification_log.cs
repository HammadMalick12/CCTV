using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.NotificationLog
{
    [Table("cs_notification_log")]
    public class Cs_notification_log: BaseEntity
    {
        [Key]
        public int Notification_id { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string Notification_type { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string Email { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string Status { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public DateTime Sent_date { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string Error { get; set; }
        public bool Is_deleted { get; set; }
    }
}
