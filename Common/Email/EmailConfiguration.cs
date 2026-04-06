using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Email
{
    public class EmailConfiguration
    {
        public string EmailFrom { get; set; }
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPass { get; set; }
        public bool? SendEmailEnable { get; set; }
        public string AdminEmail { get; set; }
        public string ConfigEmail { get; set; }
    }
}
