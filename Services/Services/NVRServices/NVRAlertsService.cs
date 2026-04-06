using AutoMapper;
using Common;
using Common.Email;
using Common.Helper;
using Common.NVR;
using DAO;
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
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Services.IServices.Dashboard;
using Services.IServices.Email;
using Services.Services.Dashboard;
using Services.Services.Email;
using System;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Services.Services.NVRServices
{
    public class NVRAlertsService : BackgroundService
    {
        private ILogging _logger;
        private readonly IMapper _mapper;
        private readonly NvrSettings _nvrSettings;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public IConfiguration _configuration;
        private readonly Channel<string> _eventChannel = Channel.CreateUnbounded<string>();
        private readonly DetectionSettings _detectionSettings;
        private readonly WebSettings _webSettings;
        private readonly IHubContext<NotificationHub> _hubContext;
        public NVRAlertsService(IConfiguration configuration,
            ILogging logger,
            IMapper mapper, IServiceScopeFactory serviceScopeFactory,
            IOptions<NvrSettings> nvrOptions,
            IHubContext<NotificationHub> hubContext,
            IOptions<DetectionSettings> detectionSettings,
            IOptions<WebSettings> webSettings)
        {
            Console.WriteLine("NVR Service Constructor Called!");
            try
            {
                _logger = logger;
                _mapper = mapper;
                _configuration = configuration;
                _serviceScopeFactory = serviceScopeFactory;
                _configuration = configuration;
                _nvrSettings = nvrOptions.Value;
                _hubContext = hubContext;
                _detectionSettings = detectionSettings.Value;
                _webSettings = webSettings.Value;
                Console.WriteLine("NVR Service Constructor Completed Successfully!");

                // Debug: Log NVR settings (mask password for security)
                _logger.Info($"NVR Settings - IP: {_nvrSettings.Ip}, Port: {_nvrSettings.Port}, Username: {_nvrSettings.Username}");
                _logger.Info($"BasePath: {_webSettings.BasePath}");
                _logger.Info($"Event Service Enabled: {_detectionSettings.IsEventServiceEnabled}");

                Console.WriteLine("NVR Service Constructor Completed Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Constructor Failed: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // ADD THIS LINE IMMEDIATELY:
            _logger.Info("NVRAlertsService Execute_async Started - Service Is Actually Running!");

            _logger.Info("NVRAlertsService Started");

            // Start background workers first
            _ = StartEventProcessingWorker(stoppingToken);
            _ = StartCameraServiceWorker(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.Info("Testing NVR connection...");
                    if (await TestNvrConnectionAsync())
                    {
                        _logger.Info("NVR connection successful. Starting event stream...");
                        await FetchEventAlertsAsync(stoppingToken);
                    }
                    else
                    {
                        _logger.Info("NVR is not reachable. Waiting 30 seconds before retry...");
                        await Task.Delay(30000, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error($"ExecuteAsync loop error: {ex.Message}");
                    await Task.Delay(30000, stoppingToken); // Wait before retry
                }
            }
        }
        private async Task<bool> TestNvrConnectionAsync()
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                var response = await client.GetAsync($"http://{_nvrSettings.Ip}:{_nvrSettings.Port}");
                _logger.Info($"NVR connection test: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.Error($"NVR connection test failed: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }
        private async Task StartCameraServiceWorker(CancellationToken cancellationToken)
        {
            try
            {
                _logger.Info("CameraService -> Started.");

                while (!cancellationToken.IsCancellationRequested)
                {
                    // Your custom camera health check / status sync logic here
                    await CheckCameraStatusAsync(cancellationToken);

                    // Delay between checks (e.g., 30 seconds)
                    await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                }

                _logger.Info("CameraService -> Stopped.");
            }
            catch (TaskCanceledException)
            {
                _logger.Info("CameraService -> Task canceled.");
            }
            catch (Exception ex)
            {
                _logger.Log($"CameraService -> Error: {ex.Message}");
            }
        }

        private async Task CheckCameraStatusAsync(CancellationToken cancellationToken)
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            _logger.Info($"Testing NVR connection to: {_nvrSettings.Ip}:{_nvrSettings.Port}");
            _logger.Info("Checking camera statuses...");

            try
            {
                string url = $"http://{_nvrSettings.Ip}:{_nvrSettings.Port}/ISAPI/ContentMgmt/InputProxy/channels";

                using (var client = new HttpClient())
                {
                    var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_nvrSettings.Username}:{_nvrSettings.Password}"));//Converts the data in ito the other format in this.
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

                    var response = await client.GetAsync(url, cancellationToken);

                    if (response.IsSuccessStatusCode) //status code is 200.
                    {
                        var xmlData = await response.Content.ReadAsStringAsync();

                        using (var reader = new NoNamespaceXmlReader(new StringReader(xmlData)))
                        {
                            var serializer = new XmlSerializer(typeof(InputProxyChannelList));
                            var channelList = (InputProxyChannelList)serializer.Deserialize(reader);//holds the data C# Data object.

                            var cameraStatusList = await GetNVRCamerasStatuses(); //camera status data. how many cameras avaialable, Channellist object.

                            if (cameraStatusList?.InputProxyChannelStatuses != null)
                            {
                                var statusDictionary = cameraStatusList.InputProxyChannelStatuses //cameraStatusList converts to dictionary object for 
                                    .ToDictionary(
                                        camera => camera.SourceInputPortDescriptor.IpAddress,
                                        camera => camera.Online
                                    );

                                var offlineCameras = new List<CamerasDTO>();

                                foreach (var channel in channelList.InputProxyChannel)
                                {
                                    string ipAddress = channel.SourceInputPortDescriptor.IpAddress;

                                    bool isOnline = statusDictionary.TryGetValue(ipAddress, out var status) ? status : false;
                                    channel.Online = isOnline;

                                    string cameraName = channel.Name ?? ipAddress;
                                    CamerasDTO camerasDTO = new CamerasDTO()
                                    {
                                        CameraId = ipAddress,
                                        CameraName = cameraName,
                                        Status = isOnline ? "Online" : "Offline",
                                        TimeStamp = DateTime.Now,
                                        Type = "Camera"
                                    };

                                    // Send SignalR notification
                                    await _hubContext.Clients.All.SendAsync("CameraStatus", camerasDTO);

                                    if (!isOnline)
                                    {
                                        _logger.Log($"Camera offline: {cameraName}");
                                        offlineCameras.Add(camerasDTO);
                                    }
                                }

                                // Send offline camera email
                                //if (offlineCameras.Any())
                                //{
                                //    Task.Run(async () =>
                                //    {
                                //        using (var scope = _serviceScopeFactory.CreateScope())
                                //        {
                                //            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                                //            await emailService.SendNotificationOnCamerasAlert(offlineCameras);
                                //        }
                                //    });

                                //}
                            }
                            else
                            {
                                _logger.Log("Camera status not available from NVR.");
                            }
                        }
                    }
                    else
                    {
                        _logger.Log($"Error fetching cameras from NVR: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Exception in CheckCameraStatusAsync: {ex.Message}");
            }
        }


        public async Task<InputProxyChannelStatusListDTO> GetNVRCamerasStatuses()
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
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
        private async Task StartEventProcessingWorker(CancellationToken cancellationToken)
        {
            int processorCount = Environment.ProcessorCount;
            int maxConcurrency = processorCount * 2;
            var semaphore = new SemaphoreSlim(maxConcurrency); //semaphore will store the object of semaphoreslim class.
            await foreach (var eventData in _eventChannel.Reader.ReadAllAsync(cancellationToken))
            {
                await semaphore.WaitAsync(cancellationToken);

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await ProcessEvent(eventData, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.Log($"Error processing event: {ex.Message}");
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, cancellationToken);
            }
        }
        private async Task FetchEventAlertsAsync(CancellationToken cancellationToken)
        {
            // Fix: Add proper SSL/TLS configuration at the start
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

            string url = $"http://{_nvrSettings.Ip}:{_nvrSettings.Port}/ISAPI/Event/notification/alertStream";

            // Fix: Create new HTTP client for each attempt (don't reuse)
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true,
                UseProxy = false
            };

            using var httpClient = new HttpClient(handler);

            // FIX: Set proper timeout and headers
            httpClient.Timeout = TimeSpan.FromMinutes(10); // Longer timeout for event streams
            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_nvrSettings.Username}:{_nvrSettings.Password}"));
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

            try
            {
                _logger.Info($"Connecting to NVR event stream: {url}");

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.Error($"NVR connection failed. Status: {response.StatusCode}, Reason: {response.ReasonPhrase}");
                    return;
                }

                _logger.Info("NVR Connected. Listening for events...");

                using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var reader = new StreamReader(stream);

                StringBuilder accumulatedData = new StringBuilder();
                string boundary = "--boundary";
                bool insideBoundary = false;

                while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync();
                    if (line == null) continue;

                    if (line.Contains(boundary))
                    {
                        if (insideBoundary && accumulatedData.Length > 0)
                        {
                            // Process the accumulated event data
                            if (_detectionSettings.IsEventServiceEnabled)
                            {
                                await _eventChannel.Writer.WriteAsync(accumulatedData.ToString(), cancellationToken);
                            }
                            accumulatedData.Clear();
                        }
                        insideBoundary = !insideBoundary;
                    }
                    else if (insideBoundary)
                    {
                        accumulatedData.AppendLine(line);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.Info("NVR event listening cancelled.");
            }
            catch (Exception ex)
            {
                _logger.Error($"NVR event stream error: {ex.Message}");
                // Don't throw, just retry after delay
            }
        }

        private async Task ProcessEvent(string eventData, CancellationToken cancellationToken)
        {
            await Task.Run(async () =>
            {
                string cleanedData = string.Empty;
                bool isThreatDetected = false;
                bool isHighAlert = false;
                bool isAlarmDetected = false;

                try
                {
                    _logger.Info("NVRService -> Event processing started.");

                    cleanedData = CleanRawData(eventData);   //reads and send the Eventdata to this function.

                    if (string.IsNullOrEmpty(cleanedData))
                    {
                        _logger.Error("Error: NVRService -> Cleaned event data is empty.");
                        return;
                    }

                    var result = await DeserializeEventData(cleanedData); //
                    result.OriginalEventType = result.EventType;  // Add This Line

                    if (result == null)
                    {
                        _logger.Error("Error: NVRService -> Event deserialization returned null.");
                        return;
                    }
                    if (result.EventType == "videoloss") //That word is not appropriate in That.
                    {
                        _logger.Info("Error: NVRService -> 'videoloss' event type detected. Skipping.");
                        return;
                    }

                    _logger.Info($"NVRService -> Event type: {result.EventType} being processed.");
                    result.EventDescription = Utility.GetEventDescription(result.EventType); //result get the values intrusion, linecrossed.
                    result.Description = result.EventDescription;  // Initialize this.

                    if (result.EventType == "alarmResult" && result.alarmResult?.Any() == true)
                    {
                        result.AlertType = "Unauthorized Person";
                        isAlarmDetected = true;
                        _logger.Info("NVRService -> Unauthorized person detected in alarmResult.");
                    }
                    else
                    {
                        string folderName = result.EventType switch
                        {
                            "linedetection" => "LineDetection",
                            "fielddetection" => "IntrusionDetection",
                            "weapon" => "WeaponDetection",
                            "fire" => "FireDetection",
                            "crowd" => "CrowdDetection",
                            _ => "OtherDetection"
                        };

                        _logger.Info($"NVRService -> Downloading background image for {result.EventType}.");
                        string imagePath = await DownloadImageAsync(result.BkgUrl, folderName);
                        if (imagePath == null)
                        {
                            _logger.Error($"Error: NVRService -> Image download failed for URL: {result.BkgUrl}");
                            return;
                        }

                        try
                        {
                            if (_detectionSettings.IsWeaponDetectionEnabled)
                            {
                                _logger.Info("NVRService -> Running weapon detection script.");
                                var (weaponDetected, detectedImagePath) = await ExecutePythonScriptAsync("WeaponDetection", imagePath, _detectionSettings.Weapon);
                                _logger.Info($"DEBUG: weaponDetected = {weaponDetected}, detectedImagePath = {detectedImagePath}");
                                if (weaponDetected)
                                {
                                    result.EventDescription = "Weapon has been detected";
                                    result.Description = "Weapon has been detected";
                                    result.EventType = "weapon";   // <<< ADD THIS
                                    result.AlertImgPath = detectedImagePath?.TrimStart('/');
                                    result.BkgUrl = imagePath?.TrimStart('/');
                                    result.IsAlert = true;
                                    isThreatDetected = true;
                                    isHighAlert = true;
                                    isAlarmDetected = true;
                                    _logger.Info("Info: NVRService -> Weapon detection successful.");
                                }
                            }

                            if (!isThreatDetected && _detectionSettings.IsFireDetectionEnabled)
                            {
                                _logger.Info("NVRService -> Running fire detection script.");
                                var (fireDetected, detectedImagePath) = await ExecutePythonScriptAsync("FireDetection", imagePath, _detectionSettings.Fire);
                                _logger.Info($"DEBUG: fireDetected = {fireDetected}, detectedImagePath = {detectedImagePath}");

                                if (fireDetected)
                                {
                                    result.EventDescription = "Fire has been detected";
                                    result.Description = "Fire has been detected";  // Added This
                                    result.EventType = "fire";
                                    result.AlertImgPath = detectedImagePath?.TrimStart('/');
                                    result.BkgUrl = imagePath?.TrimStart('/');
                                    result.IsAlert = true;
                                    isThreatDetected = true;
                                    isHighAlert = true;
                                    isAlarmDetected = true;
                                    _logger.Info("Info: NVRService -> Fire detection successful.");
                                }
                            }

                            if (!isThreatDetected && _detectionSettings.IsCrowdDetectionEnabled)
                            {
                                _logger.Info("NVRService -> Running crowd detection script.");
                                var (crowdDetected, detectedImagePath) = await ExecutePythonScriptAsync("CrowdDetection", imagePath, _detectionSettings.PeopleCount);
                                _logger.Info($"DEBUG: crowdDetected = {crowdDetected}, detectedImagePath = {detectedImagePath}");

                                if (crowdDetected)
                                {
                                    result.EventDescription = "Crowd has been detected";
                                    result.Description = "Crowd has been detected";  //ADD THIS LINE
                                    result.EventType = "crowd";     // ADD THIS
                                    result.AlertImgPath = detectedImagePath?.TrimStart('/');
                                    result.BkgUrl = imagePath?.TrimStart('/');
                                    result.IsAlert = true;
                                    isThreatDetected = true;
                                    isHighAlert = true;
                                    isAlarmDetected = true;
                                    _logger.Info("Info: NVRService -> Crowd detection successful.");
                                }
                            }

                            // Then change the condition:
                            if (!isThreatDetected && (result.OriginalEventType == "linedetection" || result.OriginalEventType == "fielddetection"))
                            {
                                result.BkgUrl = imagePath?.TrimStart('/');
                                result.AlertImgPath = imagePath?.TrimStart('/');
                                result.IsAlert = true;
                                isHighAlert = true;
                                isAlarmDetected = true;
                                _logger.Info("Info: NVRService -> Marked event as high alert due to line/field detection.");
                            }

                            if (!isThreatDetected && !result.IsAlert)
                            {
                                _logger.Info("Info: NVRService -> No threats detected. Deleting downloaded image.");
                                DeleteDownloadedImage(imagePath);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error($"Exception: NVRService -> Detection script execution error: {ex.Message}");
                        }
                    }

                    if (isAlarmDetected)
                    {
                        _logger.Info("NVRService -> Saving alert data to database.");
                        if (string.IsNullOrEmpty(result.ChannelName))   //
                        {
                            var channelInformation = GetNvrChannelInformation(result.ChannelID ?? result.DynChannelID).Result;
                            if (channelInformation != null)
                            {
                                result.ChannelName = channelInformation.Name;
                            }
                        }

                        //Here i have to add this in.
                        //Set AlertType ONCE and clearly
                        result.AlertType = result.EventType switch
                        {
                            "linedetection" => "Line Detection",
                            "fielddetection" => "Intrusion Detection",
                            "weapon" => "Weapon Detection",
                            "fire" => "Fire Detection",
                            "crowd" => "Crowd Detection",
                            _ => "OtherDetection"
                        };
                        _logger.Info($"NVRService -> AlertType set to: {result.AlertType} for EventType: {result.EventType}");
                        // Finalization Block
                        result.EventType ??= result.OriginalEventType;
                        result.EventDescription ??= result.Description;
                        result.Description ??= result.EventDescription;

                        if (string.IsNullOrEmpty(result.AlertImgPath))
                            result.AlertImgPath = result.BkgUrl;

                        if (string.IsNullOrEmpty(result.BkgUrl))
                            result.BkgUrl = result.AlertImgPath;

                        result.IsAlert = true;
                        isAlarmDetected = true;

                        await SaveAlertsInDb(result);

                        if (isHighAlert)
                        {
                            // Only set description if not already set by weapon/fire/crowd
                            if (string.IsNullOrEmpty(result.Description))
                            {
                                result.Description = "Suspicious Activity Detected";
                            }
                            _logger.Info("Info: NVRService -> Sending high alert notification to user.");
                            NotifyUserOnHighAlert(result); //It is used for sending emails/sms in this.
                        }
                    }

                    _logger.Info("NVRService -> Event processing completed.");
                }
                catch (Exception ex)
                {
                    _logger.Error($"Exception: NVRService -> Exception during event processing: {ex.Message}");
                }
            });
        }


        private void DeleteDownloadedImage(string imageLocation)
        {
            // Step 4: Optionally delete the downloaded image if no alarm is detected
            if (!string.IsNullOrEmpty(imageLocation))
            {
                string imagePath = Path.Combine(_webSettings.BasePath, imageLocation);

                // Check if the image exists before trying to delete it
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                    _logger.Info($"NVRService -> Image deleted: {imagePath}");
                }
            }
        }

        private async Task<EventsDTO> DeserializeEventData(string cleanedData)
        {
            try
            {
                if (IsXml(cleanedData))        //This code will convert the xml format data to the c# objects data.
                {
                    _logger.Log($"[DeserializeEventData] -> Process: DeserializeXML ->  Raw Data : {cleanedData}");
                    string cleanedXml = RemoveXmlNamespace(cleanedData);
                    return DeserializeXml<EventsDTO>(cleanedXml);
                }
                else if (IsJson(cleanedData))  //this will convert the data to json format.
                {
                    _logger.Log($"[DeserializeEventData] -> Process: DeserializeJSON ->  Raw Data : {cleanedData}");
                    return JsonConvert.DeserializeObject<EventsDTO>(cleanedData);
                }
            }
            catch (Exception ex)
            {
                _logger.Log($"Exception: [DeserializeEventData] -> Error during deserialization. Error: {ex.Message}");
            }
            return null;
        }

        private string CleanRawData(string rawData)
        {
            if (string.IsNullOrWhiteSpace(rawData))
            {
                throw new ArgumentException("Error: NVRService -> Input data cannot be null or empty.", nameof(rawData));
            }

            // Remove HTTP headers like Content-Type and Content-Length
            const string headerPattern = @"^(Content-(Type|Length):.*?)(\r?\n)+";
            return Regex.Replace(rawData, headerPattern, string.Empty, RegexOptions.Multiline).Trim();
        }

        private string RemoveXmlNamespace(string xml)
        {
            return Regex.Replace(xml, @"\s+xmlns=[""'][^""']+[""']", ""); //removews the xmlns spaces in the event detected from the camera.
        }

        // Helper method to deserialize XML to the model
        private T DeserializeXml<T>(string xml)
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var reader = new StringReader(xml))
            {
                return (T)serializer.Deserialize(reader);
            }
        }

        private bool IsXml(string data) => data.TrimStart().StartsWith("<");
        private bool IsJson(string data) => data.TrimStart().StartsWith("{") || data.TrimStart().StartsWith("[");

        private async Task<(bool isDetected, string outputPath)> ExecutePythonScriptAsync(string label, string imagePath, DetectionModule detectionModel)
        {
            try
            {
                _logger.Info($"[{label}] Starting script execution for image: {imagePath}");
                string scriptPath = Path.Combine(_webSettings.BasePath, detectionModel.Script);
                string modelPath = Path.Combine(_webSettings.BasePath, detectionModel.Model);
                string pythonExePath = _detectionSettings.PythonExePath;
                //string outputDir = Path.Combine(_webSettings.BasePath, _detectionSettings.OutputDirectory);
                // New line - separate folders for each detection type:

                // FIXED: Consistent output directory structure with date folders
                string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");
                string outputDir = Path.Combine(
                    _webSettings.BasePath,
                    "Documents",
                    "NVRAlerts",
                    label,  // Weapon, Fire, or Crowd
                    dateFolder
                );

                // Ensure output directory exists
                Directory.CreateDirectory(outputDir);
                _logger.Info($"[{label}] Output directory: {outputDir}");

                // Resolve the image full path robustly:
                // 1) First attempt: BasePath + imagePath (what you were doing)
                // 2) If not found, try server wwwroot: Directory.GetCurrentDirectory()/wwwroot/imagePath
                string candidate1 = Path.GetFullPath(Path.Combine(_webSettings.BasePath, imagePath.Replace('/', Path.DirectorySeparatorChar)));
                string candidate2 = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.Replace('/', Path.DirectorySeparatorChar)));
                string fullImagePath = File.Exists(candidate1) ? candidate1
                                     : File.Exists(candidate2) ? candidate2
                                     : candidate1; // fall back to candidate1 for error message

                if (!File.Exists(scriptPath))
                {
                    _logger.Error($"Error: [{label}] Python script not found at path: {scriptPath}");
                    return (false, null);
                }

                // quick python accessibility test (keep)
                try
                {
                    ProcessStartInfo testInfo = new ProcessStartInfo
                    {
                        FileName = pythonExePath,
                        Arguments = "--version",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process testProcess = Process.Start(testInfo))
                    {
                        if (testProcess == null)
                        {
                            _logger.Error($"Error: [{label}] Failed to start Python test process.");
                            return (false, null);
                        }

                        string testOutput = await testProcess.StandardOutput.ReadToEndAsync();
                        string testError = await testProcess.StandardError.ReadToEndAsync();
                        await testProcess.WaitForExitAsync();

                        if (testProcess.ExitCode != 0 || (!testOutput.Contains("Python") && !testError.Contains("Python")))
                        {
                            _logger.Error($"Error: [{label}] Python not accessible at: {pythonExePath}");
                            return (false, null);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error($"Error: [{label}] Python test failed: {ex.Message}");
                    return (false, null);
                }

                string args = $"\"{scriptPath}\" \"{fullImagePath}\" \"{modelPath}\" \"{outputDir}\" \"{detectionModel.Confidence}\" \"{detectionModel.Count}\"";
                _logger.Info($"[{label}] Executing: {pythonExePath} {args}");

                ProcessStartInfo startInfo = new()
                {
                    FileName = pythonExePath,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using Process process = Process.Start(startInfo);
                if (process == null)
                {
                    _logger.Error($"Error: [{label}] Failed to start process.");
                    return (false, null);
                }

                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                // Robust error detection:
                if (process.ExitCode != 0)
                {
                    _logger.Error($"Error: [{label}] Script exited with code {process.ExitCode}. StdErr: {error} StdOut: {output}");
                    return (false, null);
                }

                // If there is anything on stderr treat it as failure:
                if (!string.IsNullOrWhiteSpace(error))
                {
                    _logger.Error($"Error: [{label}] Script stderr: {error}");
                    return (false, null);
                }

                // If stdout contains obvious error markers, treat as failure:
                if (!string.IsNullOrWhiteSpace(output) && (output.Contains("Error:", StringComparison.OrdinalIgnoreCase) ||
                                                          output.Contains("Exception", StringComparison.OrdinalIgnoreCase) ||
                                                          output.Contains("Traceback", StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.Error($"Error: [{label}] Script returned error text in stdout: {output}");
                    return (false, null);
                }

                _logger.Info($"[{label}] Script output: {output}");

                // Determine detection: check explicit positive messages the script produces
                // Example: script should print "No weapons detected in the image." or "Weapon detected: <path>"
                bool isDetected = false;
                string extractedPath = null;

                if (!string.IsNullOrWhiteSpace(output) && output.Contains("ImgPath:", StringComparison.OrdinalIgnoreCase))
                {
                    isDetected = true;
                    // Python prints: "ImgPath: Documents\NVRAlerts\WeaponDetection\2025-12-18\...jpg"
                    int startIndex = output.IndexOf("ImgPath:", StringComparison.OrdinalIgnoreCase) + "ImgPath:".Length;
                    int endIndex = output.IndexOf('\n', startIndex);
                    if (endIndex == -1) endIndex = output.Length;

                    extractedPath = output.Substring(startIndex, endIndex - startIndex).Trim();
                    _logger.Info($"[{label}] Extracted path from Python: {extractedPath}");
                }

                if (isDetected && !string.IsNullOrEmpty(extractedPath))
                {
                    // Ensure the path uses the correct structure
                    string detectedFileName = Path.GetFileName(extractedPath);
                    string correctedPath = $"Documents/NVRAlerts/{label}/{dateFolder}/{detectedFileName}";

                    _logger.Info($"[{label}] Corrected output path: {correctedPath}");
                    return (true, correctedPath);
                }

                return (isDetected, extractedPath);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error: [{label}] Exception occurred: {ex.Message}");
                return (false, null);
            }

        }

        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30),
            DefaultRequestHeaders =
            {
                // Add common headers here if needed
            }
        };
        // Download the event image from NVR
        private async Task<string> DownloadImageAsync(string imageUrl, string documentName)
        {
            try
            {
                // Validate the input URL
                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    throw new ArgumentException("NVRService -> Image URL cannot be null or empty.", nameof(imageUrl));
                }

                // Parse the URL and extract query parameters
                var uri = new Uri(imageUrl);
                var queryParameters = System.Web.HttpUtility.ParseQueryString(uri.Query);
                string imageName = queryParameters["name"] ?? Guid.NewGuid().ToString();
                string extension = ".jpg";

                // Generate a unique filename with timestamp
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string uniqueFileName = $"{timestamp}_{Guid.NewGuid().ToString().Substring(0, 8)}_{imageName}{extension}";
                string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");

                // FIXED: Consistent folder structure for ALL detection types
                // Backend storage (wwwroot/images/)
                string wwwrootRelativePath = Path.Combine("images", documentName, dateFolder, uniqueFileName);
                string wwwrootFullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", wwwrootRelativePath);

                // Frontend access path (what will be stored in database)
                string frontendRelativePath = $"images/{documentName}/{dateFolder}/{uniqueFileName}";

                _logger.Log($"NVRService -> Image for frontendRelativePath: {frontendRelativePath}");

                // Also save to E: drive backup (original path structure)
                string eDriveRelativePath = Path.Combine("Documents", "NVRAlerts", documentName, dateFolder, uniqueFileName);
                string eDriveFullPath = Path.Combine(_webSettings.BasePath, eDriveRelativePath);

                // Create directories if they don't exist
                Directory.CreateDirectory(Path.GetDirectoryName(wwwrootFullPath));
                Directory.CreateDirectory(Path.GetDirectoryName(eDriveFullPath));

                // Download the image
                var credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{_nvrSettings.Username}:{_nvrSettings.Password}"));
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                var response = await _httpClient.GetAsync(imageUrl);
                response.EnsureSuccessStatusCode();

                // Save to both locations
                var imageBytes = await response.Content.ReadAsByteArrayAsync();

                // Save to wwwroot (for web access)
                await File.WriteAllBytesAsync(wwwrootFullPath, imageBytes);
                _logger.Log($"NVRService -> Image saved to wwwroot: {wwwrootFullPath}");

                // Save to E: drive (for backup)
                await File.WriteAllBytesAsync(eDriveFullPath, imageBytes);
                _logger.Log($"NVRService -> Image saved to E: drive: {eDriveFullPath}");

                // Return frontend-accessible path
                return frontendRelativePath;

            }
            catch (Exception ex)
            {
                _logger.Log($"NVRService -> Error downloading image URL:{imageUrl}, Error: {ex.Message}");
                return null;
            }
        }
        private async Task<InputProxyChannel> GetNvrChannelInformation(string? channelId)
        {

            try
            {
                if (string.IsNullOrEmpty(channelId))
                    return null;
                string url = $"http://{_nvrSettings.Ip}:{_nvrSettings.Port}/ISAPI/ContentMgmt/InputProxy/channels/{channelId}";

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
                        var serializer = new XmlSerializer(typeof(InputProxyChannel));
                        string cleanedXml = RemoveXmlNamespace(xmlData);
                        using (var reader = new StringReader(cleanedXml))
                        {
                            var channelInformation = (InputProxyChannel)serializer.Deserialize(reader);


                            return channelInformation; //it will give this 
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
        // Save the NVR events in the local database
        private async Task SaveAlertsInDb(EventsDTO result)
        {
            try
            {
                _logger.Info("[NVR Save] Starting to save NVR result into the local database.");

                // Add This - Double check Description is set
                if (string.IsNullOrEmpty(result.Description) && !string.IsNullOrEmpty(result.EventDescription))
                {
                    result.Description = result.EventDescription;
                }

                using var scope = _serviceScopeFactory.CreateScope();
                var eventDetailsRepository = scope.ServiceProvider.GetRequiredService<IRepository<Cs_Events>>();
                var eventFacesRepository = scope.ServiceProvider.GetRequiredService<IRepository<Cs_event_faces>>();

                // Download and set background image if available
                if (result.alarmResult?.FirstOrDefault()?.targetAttrs?.BkgUrl is string bkgUrl && !string.IsNullOrEmpty(bkgUrl))
                {
                    _logger.Info($"[NVR Save] Downloading background image from URL: {bkgUrl}");
                    string downloadedImage = await DownloadImageAsync(bkgUrl, "FaceDetection");

                    if (!string.IsNullOrEmpty(downloadedImage))
                    {
                        result.BkgUrl = downloadedImage;
                        _logger.Info("[NVR Save] Background image downloaded successfully.");
                    }
                    else
                    {
                        _logger.Error("[NVR Save] Background image download failed or returned empty path.");
                    }
                }

                // Map and save event data
                var eventData = _mapper.Map<EventsDTO, Cs_Events>(result);

                long eventId = eventDetailsRepository.Insert(eventData);
                _logger.Info($"[NVR Save] Event data inserted with EventId: {eventId}");

                // Process faces associated with alarms
                var allFaces = result.alarmResult?
                    .SelectMany(alarm => alarm.Faces ?? Enumerable.Empty<EventFacesDTO>())
                    .ToList() ?? new List<EventFacesDTO>();

                if (allFaces.Any())
                {
                    _logger.Info($"[NVR Save] {allFaces.Count} face(s) found. Starting download...");

                    var downloadTasks = allFaces.Select(async face =>
                    {
                        if (!string.IsNullOrEmpty(face.URL))
                        {
                            string faceImage = await DownloadImageAsync(face.URL, "FaceDetection");
                            if (!string.IsNullOrEmpty(faceImage))
                            {
                                face.URL = faceImage;
                                _logger.Info($"[NVR Save] Face image downloaded successfully for URL: {face.URL}");
                            }
                            else
                            {
                                _logger.Info($"[NVR Save] Failed to download face image from URL: {face.URL}");
                            }
                        }
                    });

                    await Task.WhenAll(downloadTasks);

                    var eventFaces = _mapper.Map<List<EventFacesDTO>, List<Cs_event_faces>>(allFaces);
                    eventFaces.ForEach(face => face.event_result_id = eventId);

                    foreach (var face in eventFaces)
                    {
                        eventFacesRepository.Insert(face);
                        _logger.Info($"[NVR Save] Face data inserted with EventId: {eventId}");
                    }
                }

                // Send complete event data in SignalR
                result.EventId = eventId;  // Add eventId to the result

                // Log what we're sending
                _logger.Info($"[NVR Save] Sending SignalR notification for EventId: {eventId}, Type: {result.EventType}");

                // Send the complete event object
                await _hubContext.Clients.All.SendAsync("EventNotification", new
                {
                    eventType = result?.EventType ?? "",
                    alertType = result?.AlertType ?? "",
                    eventDescription = result?.EventDescription ?? result?.Description ?? "",
                    description = result?.Description ?? result?.EventDescription ?? "",
                    alertImgPath = result?.AlertImgPath ?? "",
                    bkgUrl = result?.BkgUrl ?? "",
                    eventId = result.EventId.ToString(),
                    cameraName = result?.ChannelName ?? "",

                    // ✅ Fixed: Use DateTime.Now (not result?.DateTime)
                    timestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),

                    location = result?.ChannelName ?? "Unknown Location"
                });
                _logger.Info("[NVR Save] Event record and associated face(s) saved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error($"[NVR Save] Error saving NVR alerts to the database. Exception: {ex.Message}");
            }
        }   // Send email and SMS on high alerts
        private void NotifyUserOnHighAlert(EventsDTO obj)
        {
            try
            {
                _logger.Info("[Notify High Alert] Starting high alert notification process.");

                using var scope = _serviceScopeFactory.CreateScope();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                emailService.SendNotificationOnHighAlerts(obj);

                _logger.Info("[Notify High Alert] Email/SMS notification sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error($"[Notify High Alert] Failed to send high alert notification. Exception: {ex.Message}");
            }
        }
    }
}
