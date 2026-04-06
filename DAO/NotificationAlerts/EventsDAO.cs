using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.NotificationAlerts
{
    public class EventsDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();

        public static string GetEventById => @"SELECT * 
                                                    FROM cs_events
                                                    WHERE isnull(is_deleted,0) = 0 and event_id = @EventId";
        public static string GetDashboardTodayEventsQuery => @"SELECT * 
                                                    FROM cs_events
                                                    WHERE isnull(is_deleted,0) = 0
                                                    AND
                                                    CAST(create_date AS DATE) = CAST(GETDATE() AS DATE)";

        public static string GetDashboardTopEventsQuery => @"
                                                    SELECT TOP 15 e.*, en.event_notes
                                                    FROM cs_events e
                                                    Left join cs_events_notes en ON e.event_id = en.event_id
                                                    WHERE ISNULL(e.is_deleted, 0) = 0
                                                    --AND ISNULL(e.is_alert, 0) = 1
                                                    ORDER BY e.create_date DESC;
                                                    ";

        public static string GetDashboardTopAlertsQuery => @"
                                                    SELECT TOP 15 * 
                                                    FROM cs_events
                                                    Where isnull(is_deleted,0) = 0
                                                    AND isnull(is_alert,0) = 1
                                                    ORDER BY create_date DESC ";
        public static string GetEventNotesByEventId => @"
                                                    Select * from cs_events_notes where isnull(is_deleted,0) = 0 and event_id =@EventId";
        public static string GetPaginatedEvents => @"
                                                   SELECT * FROM cs_events
                                                   ORDER BY create_date desc
                                                   OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";

        public static string GetTotalEventsCount => @"
                                                    SELECT COUNT(*) FROM cs_events";

        public static string GridEventsListQuery => @"SELECT * FROM cs_events e WHERE ISNULL(e.is_deleted, 0) = 0 ORDER BY e.create_date DESC";

        public static string GetUpdateEventAlertQuery => @"UPDATE cs_events 
                                                    SET is_alert = @IsAlert, updated_by = @UserId,update_date = GETDATE()
                                                    WHERE event_id = @EventId";

        public static string GetEventsChartGraphQuery => @"SELECT 
    FORMAT(create_date, 'ddd') AS day_of_week, 
    event_type, 
    COUNT(*) AS event_count
FROM cs_events
WHERE create_date >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE)) and isnull(is_alert,0)=1 -- Last 7 days including today
GROUP BY FORMAT(create_date, 'ddd'), event_type
ORDER BY FORMAT(create_date, 'ddd'), event_type";
        public static string GetEventsSummaryDonutQuery => @"
    SELECT 
        event_type, 
        COUNT(*) AS event_count
    FROM cs_events
    WHERE create_date >= DATEADD(DAY, -@Days, CAST(GETDATE() AS DATE))
    GROUP BY event_type;";

    }
}
 