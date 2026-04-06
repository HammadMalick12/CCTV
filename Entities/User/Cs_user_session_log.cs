using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.User
{
    [Table("Cs_user_session_log")]
    public class Cs_user_session_log : BaseEntity
    {
        [Key]
        public long User_session_log_id { get; set; }
        public long User_id { get; set; }
        public string Session_id { get; set; }
        public string Ip_address { get; set; }
        public DateTime Login_time { get; set; }
        public DateTime? Logout_time { get; set; }
        public bool Is_deleted { get; set; }
    }
}
