using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Role
{
    [Table("cs_role_right_permission")]
    public class Cs_role_right_permissions : BaseEntity
    {
        [Key]
        public long Role_access_right_id { get; set; }

        public long? Role_id { get; set; }

        public long? Right_id { get; set; }
        [Computed]
        [Write(false)]
        public string? Right_label { get; set; }
        [Computed]
        [Write(false)]
        public string? Right_name { get; set; }
        [Computed]
        [Write(false)]
        public int Sort_order { get; set; }

        public byte? Permission_code { get; set; }
        public bool? Is_deleted { get; set; }
    }

}
