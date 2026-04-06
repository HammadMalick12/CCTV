using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Events
{
    [Table("cs_events_notes")]
    public class Cs_events_notes : BaseEntity
    {
        [Key]
        public long Note_id { get; set; }
        public long Event_id { get; set; }
        public string Event_notes { get; set; }
        public bool Is_deleted { get; set; }
    }
}
