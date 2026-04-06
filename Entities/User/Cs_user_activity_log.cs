using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.User
{
    [Table("cs_user_activity_log")]
    public class Cs_user_activity_log : BaseEntity
    {
        [Key]
        public long Activity_log_id { get; set; }
        public long Entity_id { get; set; }
        [Computed]
        [Write(false)]
        [CustomEntityAttribute(IsSearchable = true)]
        public string Entity_name { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]
        public string Area { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]
        public string Activity { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]
        public string Details { get; set; }
        public bool Is_deleted { get; set; }
    }
}
