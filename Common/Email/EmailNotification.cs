using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Email
{
    public class EmailNotification
    {

        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string EmailTitle { get; set; }
        public string EmailSubject { get; set; }
        public string HtmlContent { get; set; }
        public int NotificationId { get; set; }
    }
}
