using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Settings
{
    public class SMSConfigurationsDTO : BaseDTO
    {
        public long ConfigId { get; set; }
        public string? AccountSid { get; set; }
        public string? AccountPassword { get; set; }
        public string? FromNo { get; set; }
        public string? CountryCode { get; set; }
        public string? IPAddress { get; set; }
        public string? Port { get; set; }
        public bool SendSmsEnable { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }
}
