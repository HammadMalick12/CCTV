using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Settings
{
    public class EmailConfigurationsDTO : BaseDTO
    {
        public long ConfigId { get; set; }
        public string? EmailFrom { get; set; }
        public string? SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string? SmtpUser { get; set; }
        public string? SmtpPass { get; set; }
        public bool? SendEmailEnable { get; set; }
        public string? AdminEmail { get; set; }
        public string? ConfigEmail { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }
}
