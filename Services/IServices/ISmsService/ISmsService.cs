using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.ISmsService
{
    public interface ISmsService
    {
        bool Send(string cellNumber, string smsText,int NotificationId);
        Task<bool> SendViaAndroidGateway(string cellNumber, string smsText, int notificationId = 0);        
    }
}
