using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Role
{
    [Table("Cs_right")]
    public class Cs_rights : BaseEntity
    {
        [Key]
        public long Right_id { get; set; }
        public long Parent_right_id { get; set; } = 0;
        public string Right_name { get; set; } = string.Empty;
        public string? Right_description { get; set; }
        public string? Right_label { get; set; }
        public int? Sort_order { get; set; }
        public string? Category { get; set; }
    }
}
