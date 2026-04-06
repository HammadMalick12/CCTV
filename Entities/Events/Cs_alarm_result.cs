using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Events
{
    [Table("Cs_alarm_result")]
    public class Cs_alarm_result : BaseEntity
    {
        [Key]
        public long event_result_id { get; set; }
        public long event_id { get; set; }
        public int device_channel { get; set; }
        public string device_name { get; set; }
        public DateTime face_time{ get; set; }
        public string bkg_url { get; set; }
        public bool is_deleted { get; set; }
    }
}
