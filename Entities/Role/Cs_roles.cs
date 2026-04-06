using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Role
{
    [Table("Cs_roles")]
    public class Cs_roles : BaseEntity
    {
        [Key]
        public long Role_id { get; set; }
        public string Role_name { get; set; } = string.Empty;
        public string? Role_description { get; set; }
        public int? Landing_page { get; set; }
        [Computed]
        [Write(false)]
        public string? Landing_page_path { get; set; }
        public string? Role_code { get; set; }
        public bool? Is_deleted { get; set; }
    }
}
