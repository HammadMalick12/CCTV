using Dapper.Contrib.Extensions;
using Entities.Base;

namespace Entities.NotificationAlerts
{
    [Table("Cs_Events")]
    public class Cs_Events : BaseEntity
    {
        [Key]
        public long Event_id { get; set; }
        public string? Ip_address { get; set; }
        public int? Port_no { get; set; }
        public string? Protocol { get; set; }
        public string? Mac_address { get; set; }
        public string? Channel_id { get; set; }
        public string? Dyn_channel_id { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public DateTime Event_date { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]
        public string? Event_type { get; set; }
        public string? Event_state { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string? Description { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string? Channel_name { get; set; }
        public int? Detection_picture_count { get; set; }
        public string? Background_url { get; set; }
        public string? Bkg_url { get; set; }
        public string? Target_type { get; set; }
        public string? Ipv6_address { get; set; }
        public string? Protocol_type { get; set; }
        public int? Active_post_count { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]

        public string? Event_description { get; set; }
        public string? Detection_picture_trans_type { get; set; }
        public string? URL_certification_type { get; set; }
        [CustomEntityAttribute(IsSearchable = true)]
        public bool Is_alert { get; set; }
        public string? Alert_type { get; set; }
        public string? Alert_img_path { get; set; }
        public bool Is_deleted { get; set; }
        [Computed]
        [Write(false)]
        public string Event_notes { get; set; }
        [Computed]
        [Write(false)]
        public long Event_count { get; set; }
        [Computed]
        [Write(false)]
        public string Day_of_week { get; set; }
    }

}
