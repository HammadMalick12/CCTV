using Dapper.Contrib.Extensions;
using Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.User
{
    [Table("Cs_user_email_verification")]
    public class Cs_user_email_verification : BaseEntity
    {
        [Key]
        public long Id { get; set; }
        public long User_id { get; set; }
        public string Token { get; set; }
        public DateTime Expiry_date { get; set; }
        public bool Is_used { get; set; }
    }
}
