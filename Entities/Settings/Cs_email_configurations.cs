using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Settings
{
    [Table("cs_email_configurations")]
    public class cs_email_configurations : BaseEntity
    {
        [Key]
        public long Config_id { get; set; }
        public string Email_from { get; set; }
        public string Smtp_host { get; set; }
        public int Smtp_port { get; set; }
        public string Smtp_user { get; set; }
        public string Smtp_pass { get; set; }
        public bool? Send_email_enable { get; set; }
        public string Admin_email { get; set; }
        public string Config_email { get; set; }
        public bool? Is_default { get; set; }
        public bool? Is_active { get; set; }
        public bool? Is_deleted { get; set; }
    }
}
