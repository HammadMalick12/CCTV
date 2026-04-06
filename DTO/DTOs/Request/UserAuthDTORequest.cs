using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Request
{
    public class UserAuthDTORequest
    {
        public string? EmailAddress { get; set; }
        public string? Password { get; set; }
        public int? LoginAttemptsCount { get; set; }
        public string? UserIp { get; set; }
        public string? UserType { get; set; }
    }
}
