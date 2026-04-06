using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.User
{
    public class UserSessionLogDTO : BaseDTO
    {
        public long UserSessionLogId { get; set; }
        public long UserId { get; set; }
        public string SessionId { get; set; }
        public string IpAddress { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime LogoutTime { get; set; }
    }
}
