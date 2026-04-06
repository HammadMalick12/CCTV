using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.User
{
    [Table("Cs_user")]
    public class Cs_User : BaseEntity
    {
        [Key]
        public long User_id { get; set; }
        public string First_name { get; set; }
        public string Last_name { get; set; }
        public string Email_address { get; set; }
        public string Cnic { get; set; }
        public string Service_number { get; set; }
        public string User_type { get; set; }
        public int Role_id { get; set; }
        [Write(false)]
        [Computed]
        public string Role_name { get; set; }
        public string? Password { get; set; }
        public string? Phone { get; set; }
        public bool Is_notification_enable { get; set; }
        public DateTime? Last_login_time { get; set; }
        public string? User_photo_path { get; set; }
        public bool status { get; set; }
        public bool Is_active { get; set; }
        public bool Is_email_confirmed { get; set; }
        public bool Is_deleted { get; set; }
        [Write(false)]
        [Computed]
        public DateTime? Login_time { get; set; }
        [Write(false)]
        [Computed]
        public DateTime? Logout_time { get; set; }
        [Write(false)]
        [Computed]
        public string? Ip_address { get; set; }
    }
}
