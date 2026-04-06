using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.NotificationLog
{
    public class CsNotificationLogDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();


        public static string GetAllFailedNotificationQuery => @"select * from cs_notification_log where status='failed' and isnull(is_deleted,0)=0";
        public static string GetSMSorEmailFailQuery => @"select * from cs_notification_log where status='failed' and isnull(is_deleted,0)=0 and notification_type=@Type";
    }
}
