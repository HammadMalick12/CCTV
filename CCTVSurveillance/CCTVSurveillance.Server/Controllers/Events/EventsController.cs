using Common.Helper;
using DAO.NotificationAlerts;
using DocumentFormat.OpenXml.Wordprocessing;
using DTO.DTOs.Common;
using DTO.DTOs.Events;
using DTO.DTOs.Request;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Services.IServices.Dashboard;
using Services.IServices.Events;
using Services.Services.Events;

namespace CCTVSurveillance.Server.Controllers.Events
{
    [Route("api/events")]
    [ApiController]
    [Authorize]
    public class EventsController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IEventsService _EventService;

        public EventsController(IConfiguration configuration, ILogging logging, IEventsService EventService)
        {
            _configuration = configuration;
            _logging = logging;
            _EventService = EventService;
        }

        [HttpPost("getEventById")]
        public IActionResult GetEventById([FromBody] EventRequestDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var eventData = _EventService.GetEventById(obj.EventId);
                result.Data = eventData;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addEventNote")]
        public IActionResult addEventNote([FromBody] CsEventsNotesDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var eventData = _EventService.AddEventNotes(obj);
                result.Data = eventData;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }
        [HttpPost("getEvents")]
        public IActionResult GetEvents([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedEvents = _EventService.GetEvents(obj);

            if (paginatedEvents != null || paginatedEvents.Events.Any())
            {
                result.Data = paginatedEvents;

            }

            return new JsonResult(result);

        }

        [HttpPost("exportEvents")]
        public IActionResult ExportEvents([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedAlerts = _EventService.GetEvents(obj);

            if (paginatedAlerts == null || !paginatedAlerts.Events?.Any() == true)
            {
                result.Success = false;
                result.Message = "No event records found to export.";
                return Ok(result);
            }

            string fileUrl = _EventService.ExportAlerts(paginatedAlerts.Events);

            if (string.IsNullOrEmpty(fileUrl))
            {
                result.Success = false;
                result.Message = "Failed to export the evetns.";
                return Ok(result);
            }

            result.Data = fileUrl;
            result.Message = "Export successful.";
            return Ok(result);
        }

        [HttpPost("getAlerts")]
        public IActionResult GetAlerts([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedAlerts = _EventService.GetAlerts(obj);

            if (paginatedAlerts != null || paginatedAlerts.Events.Any())
            {
                result.Data = paginatedAlerts;

            }

            return new JsonResult(result);

        }

        [HttpPost("exportAlerts")]
        public IActionResult ExportAlerts([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedAlerts = _EventService.GetAlerts(obj);

            if (paginatedAlerts == null || !paginatedAlerts.Events?.Any() == true)
            {
                result.Success = false;
                result.Message = "No alert records found to export.";
                return Ok(result);
            }

            string fileUrl = _EventService.ExportAlerts(paginatedAlerts.Events);

            if (string.IsNullOrEmpty(fileUrl))
            {
                result.Success = false;
                result.Message = "Failed to export the alerts.";
                return Ok(result);
            }

            result.Data = fileUrl;
            result.Message = "Export successful.";
            return Ok(result);
        }





        [HttpPost("getAllNotifications")]
        public IActionResult getAllNotifications([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedAlerts = _EventService.getAllNotifications(obj);

            if (paginatedAlerts != null || paginatedAlerts.Notifications.Any())
            {
                result.Data = paginatedAlerts;

            }

            return new JsonResult(result);

        }
        [HttpPost("resendAlertNotifications")]
        public async Task<IActionResult> ResendAlertNotifications([FromBody] string type)
        {
            Result result = new Result(true);
            try
            {
                var response = await _EventService.ResendAlertNotificationsAsync(type);

                result.Data = response;
                if (response.Contains("failed") || response.Contains("Neither"))
                {
                    result.Success = false;
                    result.Message = response;
                }
                else
                {
                    result.Message = response;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logging.Fatal(ex.Message);
            }

            return new JsonResult(result);
        }

    }
}
