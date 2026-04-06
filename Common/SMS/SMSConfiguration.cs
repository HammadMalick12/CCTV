using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.SMS
{
    public class SMSConfiguration
    {
        public string ACCOUNT_SID { get; set; }
        public string ACCOUNT_PASSWORD { get; set; }
        public string FROM_NO { get; set; }
        public string TO_NO { get; set; }
        public string COUNTRYCODE { get; set; }
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public bool? SendSMSEnable { get; set; }
    }

}
