using AutoMapper;
using Common;
using Common.Helper;
using Common.NVR;
using DAO;
using DAO.NotificationAlerts;
using DAO.User;
using DTO.DTOs.Common;
using DTO.DTOs.Events;
using DTO.DTOs.NVR;
using DTO.DTOs.Response;
using DTO.DTOs.User;
using Entities.Events;
using Entities.NotificationAlerts;
using Entities.User;
using Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Services.IServices.Dashboard;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Serialization;

namespace Services.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepository<Cs_User> _UserRepository;
        private readonly IRepository<Cs_Events> _EventsRepository;
        private readonly IRepository<Cs_event_faces> _EventFacesRepository;
        private readonly IMapper _mapper;
        private ILogging _logger;
        private readonly NvrSettings _nvrSettings;
        private readonly WebSettings _webSettings;

        public DashboardService(IRepository<Cs_User> UserRepository,
            IRepository<Cs_Events> EventsRepository,
            IRepository<Cs_event_faces> EventFacesRepository,
            IMapper mapper
           , ILogging logger,
            IOptions<NvrSettings> nvrOptions,
            IOptions<WebSettings> webSettings
           )
        {
            _UserRepository = UserRepository;
            _EventsRepository = EventsRepository;
            _EventFacesRepository = EventFacesRepository;
            _mapper = mapper;
            _logger = logger;
            _nvrSettings = nvrOptions.Value;
            _webSettings = webSettings.Value;
        }

        public DashboardResponse GetDashboardSummary()
        {
            var userList = _UserRepository.GetList(Database.MAIN, UserDAO.LoadActiveInactiveUsers);

            var todayEvents = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetDashboardTodayEventsQuery);
            

            var response = new DashboardResponse
            {
                ActiveUsers = userList.Where(u => u.Is_active).Count(),
                InActiveUsers = userList.Where(u => !u.Is_active).Count(),
                AlertCount = todayEvents.Where(a => a.Is_alert).Count(),
                EventCount = todayEvents.Count()
            };

            return response;
        }

        public IEnumerable<EventsDTO> GetDashboardTopEvents()
        {
            // Retrieve top events and map them to DTOs
            var topEventsEntity = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetDashboardTopEventsQuery);
            var topEventsDTOs = _mapper.Map<IEnumerable<Cs_Events>, IEnumerable<EventsDTO>>(topEventsEntity);

            // Filter alerts of type "alarmResult" and process them
            var alarmResultAlerts = topEventsDTOs.Where(alert => alert.EventType == "alarmResult").ToList();

            if (alarmResultAlerts.Any())
            {
                var eventIds = alarmResultAlerts.Select(alert => alert.EventId).ToList();
                var commaSeparatedEventIds = string.Join(",", eventIds);
                string query = string.Format(EventFacesDAO.GetEventFacesByEventId, commaSeparatedEventIds);
                // Fetch all faces for the filtered alerts in a single query
                var faces = _EventFacesRepository.GetList(
                    Database.MAIN, query).ToList();

                // Map faces and group them by event ID
                var faceGroups = _mapper
                    .Map<List<Cs_event_faces>, List<EventFacesDTO>>(faces)
                    .GroupBy(face => face.EventResultId)
                    .ToDictionary(group => group.Key, group => group.ToList());

                // Assign faces to the corresponding alerts
                foreach (var alert in alarmResultAlerts)
                {
                    alert.alarmResult = new List<AlarmResultDTO>
                    {
                        new AlarmResultDTO
                        {
                            Faces = faceGroups.TryGetValue(alert.EventId, out var eventFaces) ? eventFaces : new List<EventFacesDTO>()
                        }
                    };
                }
            }

            return topEventsDTOs;
        }

        public IEnumerable<EventsDTO> GetDashboardTopAlerts()
        {
            // Retrieve top alerts and map them to DTOs
            var topEventsEntity = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetDashboardTopEventsQuery);
            var topEventsDTOs = _mapper.Map<IEnumerable<Cs_Events>, IEnumerable<EventsDTO>>(topEventsEntity);


            return topEventsDTOs;
        }


        public IEnumerable<UserDTO> GetActiveSurveillanceStaff(long userId)
        {
            var acriveUsers = _UserRepository.GetList(Database.MAIN, UserDAO.GetActiveSurveillanceStaffQuery,new {loginUserId=userId});
            return _mapper.Map<IEnumerable<Cs_User>, IEnumerable<UserDTO>>(acriveUsers);
        }



        public async Task<InputProxyChannelStatusListDTO> GetNVRCamerasStatuses()
        {
            try
            {
                string url = $"http://{_nvrSettings.Ip}:{_nvrSettings.Port}/ISAPI/ContentMgmt/InputProxy/channels/status";

                using (var client = new HttpClient())
                {
                    // Add authentication header
                    var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_nvrSettings.Username}:{_nvrSettings.Password}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

                    // Send GET request
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var xmlData = await response.Content.ReadAsStringAsync();

                        // Deserialize XML data to C# objects
                        using (var reader = new NoNamespaceXmlReader(new StringReader(xmlData)))
                        {
                            var serializer = new XmlSerializer(typeof(InputProxyChannelStatusListDTO));
                            var channelList = (InputProxyChannelStatusListDTO)serializer.Deserialize(reader);

                            // Return the count of cameras in the response
                            return channelList;


                        }
                    }
                    else
                    {
                        _logger.Log($"Error fetching all cameras status from NVR: Error{response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Error fetching all cameras status from NVR: Error -> {ex.Message}");
            }

            return null;
        }

        public async Task<InputProxyChannelList> GetNvrChannelsAsync()
        {

            try
            {
                string url = $"http://{_nvrSettings.Ip}:{_nvrSettings.Port}/ISAPI/ContentMgmt/InputProxy/channels";

                using (var client = new HttpClient())
                {
                    // Add authentication header
                    var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_nvrSettings.Username}:{_nvrSettings.Password}"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

                    // Send GET request
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var xmlData = await response.Content.ReadAsStringAsync();

                        // Deserialize XML data to C# objects
                        using (var reader = new NoNamespaceXmlReader(new StringReader(xmlData)))
                        {
                            var serializer = new XmlSerializer(typeof(InputProxyChannelList));
                            var channelList = (InputProxyChannelList)serializer.Deserialize(reader);

                            // Fetch camera statuses from NVR
                            var cameraStatusList = await GetNVRCamerasStatuses(); // Fetch NVR camera statuses

                            if (cameraStatusList != null && cameraStatusList.InputProxyChannelStatuses != null)
                            {
                                // Convert camera statuses into a dictionary (IP -> Status)
                                var statusDictionary = cameraStatusList.InputProxyChannelStatuses
                                    .ToDictionary(
                                        camera => camera.SourceInputPortDescriptor.IpAddress,  // Key: Camera IP
                                        camera => camera.Online
                                    );

                                // Map statuses to the corresponding channels in channelList
                                foreach (var channel in channelList.InputProxyChannel)
                                {
                                    string ipAddress = channel.SourceInputPortDescriptor.IpAddress;

                                    channel.Online = statusDictionary.TryGetValue(ipAddress, out var status) ? status : false;
                                }
                            }
                            else
                            {
                                _logger.Log("Failed to retrieve camera statuses. Setting all statuses to Unknown.");
                                foreach (var channel in channelList.InputProxyChannel)
                                {
                                    channel.Online = false;
                                }
                            }


                            return channelList;


                        }
                    }
                    else
                    {
                        _logger.Log($"Error fetching all cameras list from NVR: Error{response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Error fetching all cameras list from NVR: Error -> {ex.Message}");
            }

            return null;
            
        }

        public object GetEventsGraphRecord()
        {
            var recordEntity = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetEventsChartGraphQuery).ToList();

            var result = _mapper.Map<List<Cs_Events>, List<EventHistoryGraphDTO>>(recordEntity);

            // Get the last 7 days dynamically (starting from today)
            var weekDays = Enumerable.Range(0, 7)
                .Select(i => DateTime.UtcNow.AddDays(-i).ToString("ddd")) // "Mon", "Tue", etc.
                .Reverse()
                .ToList();

            // Define event types with colors
            var eventTypes = new Dictionary<string, string>
            {
                { "Motion", "#87CEEB" },
                { "Unauthorized Person", "#F2A52A" },
                { "Line", "#8EC591" },
                { "Intrusion", "#ff8080" }
            };

            // Initialize dataset dictionary with 0 counts
            var eventCounts = eventTypes.Keys.ToDictionary(
                key => key,
                key => new int[7]  // 7 days of the week
            );

            // Fill eventCounts with actual data
            foreach (var record in result)
            {
                string mappedEventType = Utility.GetEventType(record.EventType); // Convert event type

                int dayIndex = weekDays.IndexOf(record.DayOfWeek);
                if (dayIndex != -1 && eventCounts.ContainsKey(mappedEventType))
                {
                    eventCounts[mappedEventType][dayIndex] = record.EventCount;
                }
            }

            // Construct datasets
            var datasets = eventTypes.Select(et => new
            {
                label = et.Key,
                data = eventCounts[et.Key],
                backgroundColor = et.Value
            }).ToList();

            var response = new
            {
                labels = weekDays,
                datasets
            };

            return response;
        }

        public object GetEventSummaryChartRecord(int days)
        {
            var recordEntity = _EventsRepository.GetList(Database.MAIN, EventsDAO.GetEventsSummaryDonutQuery, new { Days = days }).ToList();

            var result = _mapper.Map<List<Cs_Events>, List<EventHistoryGraphDTO>>(recordEntity);

            // Define event types with colors
        var eventTypes = new Dictionary<string, string>
        {
             { "Motion", "#87CEEB" },
             { "Unauthorized Person", "#F2A52A" },
             { "Line", "#8EC591" },
             { "Intrusion", "#ff8080" },
        };

            // Initialize event counts
            var eventCounts = eventTypes.Keys.ToDictionary(key => key, key => 0);

            // Fill eventCounts with actual data
            int totalEvents = 0;
            foreach (var record in result)
            {
                string mappedEventType = Utility.GetEventType(record.EventType);
                if (eventCounts.ContainsKey(mappedEventType))
                {
                    eventCounts[mappedEventType] += record.EventCount;
                    totalEvents += record.EventCount;
                }
            }

            var datasetData = eventCounts.Values
                .Select(count => totalEvents > 0 ? Math.Round((count * 100.0 / totalEvents), 2) : 0)
                .ToArray();


            var response = new
            {
                labels = eventTypes.Keys,
                datasets = new[]
                {
            new {
                data = datasetData,
                backgroundColor = eventTypes.Values,
                borderWidth = 0
            }
        }
            };

            return response;
        }

        public bool CheckDriveCapacity()
        {
            try
            {
                DriveInfo drive = new DriveInfo(_webSettings.DrivePath);
                if (drive.IsReady)
                {
                    double freeSpaceGB = drive.AvailableFreeSpace / (1024.0 * 1024 * 1024);
                    return freeSpaceGB < _webSettings.DriveFreeSpaceLimit; 
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking drive space: {ex.Message}");
            }
            return false; // Return false if an error occurs
        }

        public async Task<CamerasStatusCountResponseDTO> getNVRCamerasStatusesCount()
        {
            int activeCameras = 0;
            int inactiveCameras = 0;
            try
            {
                InputProxyChannelStatusListDTO nvrCamerasresponse = await GetNVRCamerasStatuses();
                if (nvrCamerasresponse != null && nvrCamerasresponse.InputProxyChannelStatuses != null)
                {
                    activeCameras = nvrCamerasresponse.InputProxyChannelStatuses.Count(cam => cam.Online);
                    inactiveCameras = nvrCamerasresponse.InputProxyChannelStatuses.Count(cam => !cam.Online);
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Error: Method: GetNVRCamerasStatuses -> Exception:{ex.Message}");
            }

            var response = new CamerasStatusCountResponseDTO
            {
                OnlineCamerasCount = activeCameras,
                OfflineCamerasCount = inactiveCameras
            };

            return response;
        }
    }
}
