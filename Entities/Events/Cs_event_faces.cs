using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Events
{
    [Table("cs_event_faces")]
    public class Cs_event_faces : BaseEntity
    {
        [Key]
        public long event_face_id { get; set; }
        public long event_result_id { get; set; }
        public  string face_url { get; set; }
        public string prompt { get; set; }
        public bool contrast_status { get; set; }
        public bool realTime_contrast { get; set; }
        public int remain_report_num { get; set; }
        public string uid { get; set; }
        public string liveness_detection_status { get; set; }
        public string face_expression { get; set; }
        public string age { get; set; }
        public string gender { get; set; }
        public bool is_deleted { get; set; }
    }
}
