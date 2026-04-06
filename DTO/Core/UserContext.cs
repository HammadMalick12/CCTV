using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Core
{
    public class UserContext
    {
        public string AuthToken { get; set; }
        public UserAuthDTO User { get; set; }
    }
}
