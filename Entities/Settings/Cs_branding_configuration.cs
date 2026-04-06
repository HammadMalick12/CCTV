using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Settings
{
    [Table("Cs_branding_configuration")]
    public class Cs_branding_configuration :BaseEntity
    {
        [Key]
        public long Config_id { get; set; }
        public string Application_name { get; set; }
        public string Tag_line { get; set; }
        public string Brand_color { get; set; }
        public string Logo_url { get; set; }
        public string Favicon_url { get; set; }
        public string Footer_text { get; set; }
        public bool? Is_default { get; set; }
        public bool? Is_active { get; set; }
        public bool? Is_deleted { get; set; }
    }
}
