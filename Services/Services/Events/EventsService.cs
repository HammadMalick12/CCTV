using AutoMapper;
using ClosedXML.Excel;
using Common;
using Common.Email;
using Common.Template;
using DAO;
using DAO.NotificationAlerts;
using DAO.NotificationLog;
using DAO.User;
using DTO.DTOs.Common;
using DTO.DTOs.Events;
using DTO.DTOs.NotificationLog;
using DTO.DTOs.User;
using Entities.Events;
using Entities.NotificationAlerts;
using Entities.NotificationLog;
using Entities.User;
using Logging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Services.IServices.Email;
using Services.IServices.Events;
using Services.IServices.ISmsService;
using Services.IServices.User;
using System.Drawing;

namespace Services.Services.Events
{
    public class EventsService : IEventsService
    {
        private readonly IRepository<Cs_Events> _EventsRepository;
        private readonly IRepository<Cs_event_faces> _EventFacesRepository;
        private readonly IRepository<Cs_events_notes> _EventNotesRepository;
        private readonly IRepository<Cs_User> _UserRespository;
        private readonly IRepository<Cs_notification_log> _NotificationRespository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly ISmsService _sMSService;
        private readonly IUserActivityLog _activityLogService;

        private ILogging _logger;
        public IConfiguration _configuration;
        private readonly WebSettings _webSettings;
        private readonly IHubContext<NotificationHub> _hubContext;

        public EventsService(IRepository<Cs_Events> EventsRepository,
            IRepository<Cs_event_faces> EventFacesRepository,
            IRepository<Cs_events_notes> EventNotesRepository,
            IRepository<Cs_User> UserRespository,
            IRepository<Cs_notification_log> NotificationRespository,
            IConfiguration configuration,
            IEmailService emailService,
            ISmsService sMSService,
            IMapper mapper,
            ILogging logger,
            IOptions<WebSettings> webSettings,
            IUserActivityLog activityLogService,
            IHubContext<NotificationHub> hubContext)
        {
            _EventsRepository = EventsRepository;
            _EventFacesRepository = EventFacesRepository;
            _EventNotesRepository = EventNotesRepository;
            _NotificationRespository = NotificationRespository;
            _configuration = configuration;
            _UserRespository = UserRespository;
            _emailService = emailService;
            _sMSService = sMSService;
            _activityLogService = activityLogService;
            _mapper = mapper;
            _logger = logger;
            _webSettings = webSettings.Value;

            _hubContext = hubContext;
        }
        public EventsDTO GetEventById(long id)
        {
            var eventEntity = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetEventById, new { EventId = id }).FirstOrDefault();
            var eventDTO = _mapper.Map<Cs_Events, EventsDTO>(eventEntity);
            if (eventDTO != null && eventDTO.EventType == "alarmResult")
            {
                string query = string.Format(EventFacesDAO.GetEventFacesByEventId, eventDTO.EventId);

                var facesEntity = _EventFacesRepository.GetList(
                   Database.MAIN, query).ToList();
                var facesDTO = _mapper
                    .Map<List<Cs_event_faces>, List<EventFacesDTO>>(facesEntity);

                eventDTO.alarmResult = new List<AlarmResultDTO>
                    {
                        new AlarmResultDTO
                        {
                            Faces = facesDTO
                        }
                    };


            }
            if (eventDTO != null)
            {
                var eventNotesEntity = _EventNotesRepository.GetList(Database.MAIN, EventsDAO.GetEventNotesByEventId, new { EventId = id }).ToList();

                eventDTO.csEventsNotes = eventNotesEntity.Any()
                    ? _mapper.Map<List<CsEventsNotesDTO>>(eventNotesEntity)
                    : null;
            }

            return eventDTO;
        }

        public bool AddEventNotes(CsEventsNotesDTO obj)
        {
            bool isSuccess = false;

            try
            {
                long actorId = 0;
                if (!string.IsNullOrEmpty(obj.EncUserID))
                    actorId = long.Parse(obj.EncUserID);

                obj.UpdatedBy = actorId;
                var eventNoteEntity = _mapper.Map<Cs_events_notes>(obj);

                _EventNotesRepository.Insert(eventNoteEntity);

                _EventsRepository.ExecuteQuery(EventsDAO.GetUpdateEventAlertQuery, new { IsAlert = true, UserId = actorId, EventId = obj.EventId });

                //Add log here

                var actorUser = _UserRespository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

                string actorUserInfo = actorUser != null
                    ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                    : $"User ID {actorId}";

                // Create log details
                string details = $"User '{actorUserInfo}' added notes to Event ID {obj.EventId}.\n" +
                                 $"Event Type: {obj.EventType}, Location: {obj.EventLocation}, Time: {obj.EventDate}\n" +
                                 $"Notes: {obj.EventNotes}";

                _activityLogService.Add(new UserActivityLogDTO
                {
                    Activity = "AddEventNote",
                    Area = "Events",
                    Details = details,
                    EncUserID = obj.EncUserID
                });

                if (obj.IsNotificationEnable)
                {
                    var getIsAlertUserList = _UserRespository.GetList(Database.MAIN, UserDAO.GetIsAlertUsers);
                    Task.Run(async () =>
                    {
                        foreach (var isAlertUserList in getIsAlertUserList)
                        {
                            if (!string.IsNullOrEmpty(isAlertUserList.Email_address))
                            {
                                string subPath = EmailTemplates.SecurityAlertEmailTemplate;
                                string htmlFilePath = $"{_webSettings.BasePath}{subPath}";
                                string htmlContent = await File.ReadAllTextAsync(htmlFilePath);
                                string modifiedHtmlContent = htmlContent
                                .Replace("[RecipientName]", isAlertUserList.First_name + " " + isAlertUserList.Last_name).Replace("[EventType]", obj.EventType)
                                .Replace("[EventDate]", obj.EventDate)
                                .Replace("[EventLocation]", obj.EventLocation)
                                .Replace("[EventDescription]", obj.EventNotes)
                                .Replace("[websiteUrl]", _webSettings.websiteUrl);
                                await _emailService.EmailNotification(new EmailNotification
                                {
                                    EmailSubject = "Security Alert: Suspicious Activity Detected",
                                    UserEmail = isAlertUserList.Email_address,
                                    HtmlContent = modifiedHtmlContent
                                }); ;

                            }
                            if (!string.IsNullOrEmpty(isAlertUserList.Phone))
                            {
                                string subPathSMS = SMSTemplates.SecurityAlertSMSTemplate;
                                string smsFilePath = $"{_webSettings.BasePath}{subPathSMS}";
                                string SMSContent = File.ReadAllText(smsFilePath);
                                string modifiedSMSContent = SMSContent
                                .Replace("[EventType]", obj.EventType)
                                .Replace("[Location]", obj.EventLocation)
                                .Replace("[Timestamp]", obj.EventDate)
                                .Replace("[staffNotes]", obj.EventNotes);
                                _sMSService.SendViaAndroidGateway(isAlertUserList.Phone, modifiedSMSContent, 0);
                            }

                        }
                    });

                }

                isSuccess = true;
            }
            catch (Exception ex)
            {
                _logger.Fatal($"Error while adding event notes: {ex.Message}");
            }

            return isSuccess;
        }
        public PaginatedEventsDTO GetEvents(PaginationParamsDTO obj)
        {
            string query = @"SELECT * FROM cs_events where  isnull(is_alert ,0)=0 and [SEARCHCRITERIA]  order by create_date desc";

            if (!string.IsNullOrEmpty(obj.ExtraParams[0]))
            {
                obj.ExtraParams[0] = obj.ExtraParams[0].Replace("'", "");
            }
            if (!string.IsNullOrEmpty(obj.SortColumn) && !string.IsNullOrEmpty(obj.SortOrder))
            {
                int orderByIndex = query.ToLower().IndexOf("order by");
                //int endIndex = query.LastIndexOf("desc");
                query = query.Substring(0, orderByIndex);
                string sortClause = CsEventsSortMap.GetSortClause(obj.SortColumn, obj.SortOrder);
                query = query.Insert(orderByIndex, sortClause);
            }
            query = query.AppendPagination();

            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[0]))
                query = query.AppendSearchCriteria<Cs_Events>(obj.ExtraParams[0]);
            else
            {
                query = query.Replace("and [SEARCHCRITERIA]", "");
            }

            //Append sorting


            var entityRecord = _EventsRepository.GetList(Database.MAIN, query, new
            {
                @offset = (obj.PageNumber - 1) * obj.PageSize,
                @pageSize = obj.PageSize
            });

            var MappedResult = _mapper.Map<IEnumerable<Cs_Events>, IEnumerable<EventsDTO>>(entityRecord).ToList();

            string countQuery = "SELECT event_id FROM cs_events where ISNULL(is_alert,0) = 0 and [SEARCHCRITERIA] order by create_date desc";

            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[0]))
                countQuery = countQuery.AppendSearchCriteria<Cs_Events>(obj.ExtraParams[0]);
            else
            {
                countQuery = countQuery.Replace("and [SEARCHCRITERIA]", "");
            }
            var countResult = _EventsRepository.GetList(Database.MAIN, countQuery, new
            {
                @status = obj.ExtraParams[0],
            });

            // Create the paginated result
            var result = new PaginatedEventsDTO
            {
                Events = MappedResult,
                TotalCount = countResult.Count(),
                PageNumber = obj.PageNumber,
                PageSize = obj.PageSize,
                TotalPages = (int)Math.Ceiling((double)countResult.Count() / obj.PageSize)
            };

            return result;
        }


        public PaginatedEventsDTO GetAlerts(PaginationParamsDTO obj)
        {

            // Base query
            string query = @"SELECT e.*, n.event_notes 
    FROM cs_events e
    LEFT JOIN (
        SELECT event_id, event_notes
        FROM cs_events_notes cn
        WHERE create_date = (
            SELECT MAX(create_date) FROM cs_events_notes WHERE event_id = cn.event_id
        )
    ) n ON e.event_id = n.event_id
    WHERE ISNULL(e.is_alert, 0) = 1 AND [SEARCHCRITERIA] 
    ORDER BY e.create_date DESC";

            if (!string.IsNullOrEmpty(obj.ExtraParams[0]))
            {
                obj.ExtraParams[0] = obj.ExtraParams[0].Replace("'", "");
            }
            if (!string.IsNullOrEmpty(obj.SortColumn) && !string.IsNullOrEmpty(obj.SortOrder))
            {
                int orderByIndex = query.ToLower().IndexOf("order by");
                //int endIndex = query.LastIndexOf("desc");
                query = query.Substring(0, orderByIndex);
                string sortClause = CsEventsSortMap.GetSortClause(obj.SortColumn, obj.SortOrder);
                query = query.Insert(orderByIndex, sortClause);
            }
            query = query.AppendPagination();

            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[0]))
                query = query.AppendSearchCriteria<Cs_Events>(obj.ExtraParams[0]);
            else
            {
                query = query.Replace("AND [SEARCHCRITERIA]", "");
            }


            var entityRecord = _EventsRepository.GetList(Database.MAIN, query, new
            {
                @offset = (obj.PageNumber - 1) * obj.PageSize,
                @pageSize = obj.PageSize
            });

            var MappedResult = _mapper.Map<IEnumerable<Cs_Events>, IEnumerable<EventsDTO>>(entityRecord).ToList();

            string countQuery = "SELECT event_id FROM cs_events where ISNULL(is_alert,0) = 1 and [SEARCHCRITERIA] order by create_date desc";

            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[0]))
                countQuery = countQuery.AppendSearchCriteria<Cs_Events>(obj.ExtraParams[0]);
            else
            {
                countQuery = countQuery.Replace("and [SEARCHCRITERIA]", "");
            }
            var countResult = _EventsRepository.GetList(Database.MAIN, countQuery, new
            {
                @status = obj.ExtraParams[0],
            });

            // Create the paginated result
            var result = new PaginatedEventsDTO
            {
                Events = MappedResult,
                TotalCount = countResult.Count(),
                PageNumber = obj.PageNumber,
                PageSize = obj.PageSize,
                TotalPages = (int)Math.Ceiling((double)countResult.Count() / obj.PageSize)
            };

            Task.Run(() =>
            {
                _hubContext.Clients.All.SendAsync("EventNotification", new
                {
                    eventId = 10,
                    message = $"Event occurs with eventId- {10}"
                });
            });

            return result;
        }

        public async Task<string> ResendAlertNotificationsAsync(string type)
        {
            try
            {
                if (string.IsNullOrEmpty(type))
                    return "Invalid type provided.";

                type = type.ToLower();
                List<Cs_notification_log> failedNotifications = type switch
                {
                    "all" => _NotificationRespository.GetList(Database.MAIN, CsNotificationLogDAO.GetAllFailedNotificationQuery).ToList(),
                    "sms" or "email" => _NotificationRespository.GetList(Database.MAIN, CsNotificationLogDAO.GetSMSorEmailFailQuery, new { Type = type }).ToList(),
                    _ => null
                };

                if (failedNotifications == null)
                    return "Invalid type provided.";

                if (!failedNotifications.Any())
                    return type switch
                    {
                        "all" => "No emails or SMS were found to be sent.",
                        "email" => "No failed emails were found to be sent.",
                        "sms" => "No failed SMS were found to be sent.",
                        _ => "Invalid type provided."
                    };

                var emailTasks = new List<Task>();
                var smsTasks = new List<Task>();

                foreach (var notification in failedNotifications)
                {
                    if ((type == "all" || type == "email") && !string.IsNullOrEmpty(notification.Email))
                    {
                        emailTasks.Add(Task.Run(async () =>
                        {
                            bool emailSent = await _emailService.EmailNotification(new EmailNotification
                            {
                                EmailSubject = notification.Subject,
                                UserEmail = notification.Email,
                                HtmlContent = notification.Message,
                                NotificationId = notification.Notification_id
                            });

                            if (emailSent)
                            {
                                notification.Status = "sent";
                                _NotificationRespository.Update(notification);
                            }
                        }));
                    }

                    if ((type == "all" || type == "sms") && !string.IsNullOrEmpty(notification.Phone))
                    {
                        smsTasks.Add(Task.Run(async () =>
                        {
                            bool smsSent = await _sMSService.SendViaAndroidGateway(notification.Phone, notification.Message, notification.Notification_id);

                            if (smsSent)
                            {
                                notification.Status = "sent";
                                _NotificationRespository.Update(notification);
                            }
                        }));
                    }
                }

                await Task.WhenAll(emailTasks);
                await Task.WhenAll(smsTasks);

                bool emailSuccess = emailTasks.Count == 0 || emailTasks.All(t => t.IsCompletedSuccessfully);
                bool smsSuccess = smsTasks.Count == 0 || smsTasks.All(t => t.IsCompletedSuccessfully);

                return type switch
                {
                    "all" when emailSuccess && smsSuccess => "Both email and SMS notifications were successfully sent.",
                    "all" when emailSuccess => "Emails were sent, but SMS failed due to an error.",
                    "all" when smsSuccess => "SMS were sent, but emails failed due to an error.",
                    "all" => "Neither emails nor SMS could be sent.",
                    "email" => emailSuccess ? "Emails were successfully sent." : "Emails failed to send.",
                    "sms" => smsSuccess ? "SMS were successfully sent." : "SMS failed to send.",
                    _ => "Unknown error occurred."
                };
            }
            catch (Exception ex)
            {
                _logger.Fatal($"Method: ResendAlertNotifications Failed. Exception: {ex}");
                return $"An error occurred: {ex.Message}";
            }
        }


        public PaginatedNotificationDTO getAllNotifications(PaginationParamsDTO obj)
        {

            // Base query
            string query = @"SELECT * FROM cs_notification_log WHERE 1=1 and [SEARCHCRITERIA] order by create_date desc";

            if (!string.IsNullOrEmpty(obj.ExtraParams[0]))
            {
                query = query.Replace("WHERE 1=1", "WHERE notification_type = @notificationtype");
            }
            if (!string.IsNullOrEmpty(obj.ExtraParams[1]))
            {
                obj.ExtraParams[1] = obj.ExtraParams[1].Replace("'", "");
            }
            if (!string.IsNullOrEmpty(obj.SortColumn) && !string.IsNullOrEmpty(obj.SortOrder))
            {
                int orderByIndex = query.ToLower().IndexOf("order by");
                //int endIndex = query.LastIndexOf("desc");
                query = query.Substring(0, orderByIndex);
                string sortClause = CsNotificationLog.GetSortClause(obj.SortColumn, obj.SortOrder);
                query = query.Insert(orderByIndex, sortClause);
            }
            query = query.AppendPagination();

            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[1]))
            {

                query = query.AppendSearchCriteria<Cs_notification_log>(obj.ExtraParams[1]);
            }
            else
            {
                query = query.Replace("and [SEARCHCRITERIA]", "");
            }



            var entityRecord = _NotificationRespository.GetList(Database.MAIN, query, new
            {
                @notificationtype = obj.ExtraParams[0],
                @offset = (obj.PageNumber - 1) * obj.PageSize,
                @pageSize = obj.PageSize
            });

            var MappedResult = _mapper.Map<IEnumerable<Cs_notification_log>, IEnumerable<CsNotificationLogDTO>>(entityRecord).ToList();

            string countQuery = "SELECT * FROM cs_notification_log  where 1=1 and [SEARCHCRITERIA] order by create_date desc";

            if (!string.IsNullOrEmpty(obj.ExtraParams[0]))
            {
                countQuery = countQuery.Replace("where 1=1", "WHERE notification_type = @notificationtype");
            }
            if (obj.ExtraParams.Length > 0 && !string.IsNullOrEmpty(obj.ExtraParams[1]))
            {

                countQuery = countQuery.AppendSearchCriteria<Cs_notification_log>(obj.ExtraParams[1]);
            }
            else
            {
                countQuery = countQuery.Replace("and [SEARCHCRITERIA]", "");
            }
            var countResult = _NotificationRespository.GetList(Database.MAIN, countQuery, new
            {
                @notificationtype = obj.ExtraParams[0],
            });

            // Create the paginated result
            var result = new PaginatedNotificationDTO
            {
                Notifications = MappedResult,
                TotalCount = countResult.Count(),
                PageNumber = obj.PageNumber,
                PageSize = obj.PageSize,
                TotalPages = (int)Math.Ceiling((double)countResult.Count() / obj.PageSize)
            };

            return result;
        }

        public string ExportAlerts(List<EventsDTO> events)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Event Alerts");

                // === 1. Header Titles ===
                var headers = new[]
                {
                    "Event ID",
                    "IP Address",
                    "Port No",
                    "Protocol Type",
                    "MAC Address",
                    "Channel ID",
                    "Date Time",
                    "Event Type",
                    "Event Description",
                    "Channel Name"
            // Add back more fields if you uncomment data below
        };

                int headerCount = headers.Length;

                // === 2. Title Row (Merged across the number of columns) ===
                worksheet.Cell("A1").Value = "Event Alerts Report";
                worksheet.Range(1, 1, 1, headerCount).Merge(); // Dynamically merge title row
                worksheet.Cell("A1").Style.Font.Bold = true;
                worksheet.Cell("A1").Style.Font.FontSize = 16;
                worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // === 3. Header Row ===
                for (int i = 0; i < headerCount; i++)
                {
                    var cell = worksheet.Cell(2, i + 1);
                    cell.Value = headers[i];

                    // Header Styling
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.BlueGreen;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // === 4. Data Rows ===
                int row = 3;
                foreach (var e in events)
                {
                    worksheet.Cell(row, 1).Value = e.EventId;
                    worksheet.Cell(row, 2).Value = e.IpAddress;
                    worksheet.Cell(row, 3).Value = e.PortNo;
                    worksheet.Cell(row, 4).Value = e.ProtocolType;
                    worksheet.Cell(row, 5).Value = e.MacAddress;
                    worksheet.Cell(row, 6).Value = string.IsNullOrWhiteSpace(e.ChannelID) ? e.DynChannelID : e.ChannelID;
                    worksheet.Cell(row, 7).Value = e.DateTime;
                    worksheet.Cell(row, 8).Value = e.EventType;
                    worksheet.Cell(row, 9).Value = e.EventDescription;
                    worksheet.Cell(row, 10).Value = e.ChannelName;
                    row++;
                }

                // === 5. Auto-Fit Columns ===
                worksheet.Columns().AdjustToContents();

                // === 6. Export as Base64 or Save to Disk ===
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var fileBytes = stream.ToArray();

                    var fileName = $"Events_{DateTime.Now:yyyyMMdd_HHmmss}";
                    var fileUrl = SaveExportFile(fileBytes, "EventExports", fileName, ".xlsx");

                    return fileUrl;
                }
            }
        }


        private string SaveExportFile(byte[] fileBytes, string documentName, string fileName, string extension)
        {
            string relativePath = Path.Combine("Documents", "AlertExportFiles", documentName, DateTime.Now.ToString("yyyy-MM-dd"));
            string fullDirPath = Path.Combine(_webSettings.BasePath, relativePath);

            if (!Directory.Exists(fullDirPath))
                Directory.CreateDirectory(fullDirPath);

            string finalFileName = $"{fileName}{extension}";
            string fullFilePath = Path.Combine(fullDirPath, finalFileName);

            File.WriteAllBytes(fullFilePath, fileBytes);

            return $"{_webSettings.websiteUrl}/Documents/AlertExportFiles/{documentName}/{DateTime.Now:yyyy-MM-dd}/{finalFileName}";
        }


    }
}