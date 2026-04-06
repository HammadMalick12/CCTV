using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.NotificationAlerts
{
    public class EventFacesDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetEventFacesByEventId => @"SELECT * FROM cs_event_faces WHERE event_result_id IN ({0}) and ISNULL(is_deleted,0) = 0";
    }
}
