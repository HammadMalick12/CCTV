using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Settings
{
    [Table("Cs_sms_configurations")]
    public class Cs_sms_configurations :BaseEntity
    {
        [Key]
        public long Config_id { get; set; }
        public string Account_sid { get; set; }
        public string Account_password { get; set; }
        public string From_no { get; set; }
        public string Country_code { get; set; }
        public string Ip_address { get; set; }
        public string Port { get; set; }
        public bool? Send_sms_enable { get; set; }
        public bool? Is_default { get; set; }
        public bool? Is_active { get; set; }
        public bool? Is_deleted { get; set; }
    }
}
