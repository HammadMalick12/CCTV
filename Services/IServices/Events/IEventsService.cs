using Common.Helper;
using DAO.NotificationAlerts;
using DTO.DTOs.Common;
using DTO.DTOs.Events;
using DTO.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Events
{
    public interface IEventsService
    {
        public EventsDTO GetEventById(long id);
        public bool AddEventNotes(CsEventsNotesDTO obj);
        public PaginatedEventsDTO GetEvents(PaginationParamsDTO obj);
        public PaginatedEventsDTO GetAlerts(PaginationParamsDTO obj);
        public string ExportAlerts(List<EventsDTO> events);
        public Task<string> ResendAlertNotificationsAsync(string type);
        public PaginatedNotificationDTO getAllNotifications(PaginationParamsDTO obj);


    }
}
