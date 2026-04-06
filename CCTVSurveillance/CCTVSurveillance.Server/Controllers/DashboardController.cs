using Common;
using Common.Helper;
using Common.NVR;
using DAO.User;
using DTO.DTOs.Request;
using DTO.DTOs.Response;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Services.IServices.Dashboard;

namespace CCTVSurveillance.Server.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IDashboardService _dashboardService;
        private readonly NvrSettings _nvrSettings;


        public DashboardController(IConfiguration configuration, ILogging logging, IDashboardService dashboardService, IOptions<NvrSettings> nvrOptions)
        {
            _configuration = configuration;
            _logging = logging;
            _dashboardService = dashboardService;
            _nvrSettings = nvrOptions.Value;
        }

        //Get Dashboard summary record
        [HttpGet("getDashboardSummary")]
        public IActionResult GetDashboardSummary()
        {
            Result result = new Result(true);
            try
            {
                var summaryData = _dashboardService.GetDashboardSummary();
                
                result.Data = summaryData;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }
        //Test for code merge into main branch
        [HttpGet("getDashboardTopEvents")]
        public IActionResult GetDashboardTopEvents()
        {
            Result result = new Result(true);
            try
            {
                var alerts = _dashboardService.GetDashboardTopEvents();
                result.Data = alerts;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("getDashboardTopAlerts")]
        public IActionResult GetDashboardTopAlerts()
        {
            Result result = new Result(true);
            try
            {
                var alerts = _dashboardService.GetDashboardTopAlerts();
                result.Data = alerts;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        

        [HttpPost("getActiveSurviellanceStaff")]
        public IActionResult GetActiveSurviellanceStaff([FromBody] UserRequestDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var activeUsers = _dashboardService.GetActiveSurveillanceStaff(obj.UserId);
                
                result.Data = activeUsers;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("getNVRCamerasStatusesCount")]
        public IActionResult getNVRCamerasStatusesCount()
        {
            Result result = new Result(true);
            try
            {
                var alerts = _dashboardService.getNVRCamerasStatusesCount().Result;
                result.Data = alerts;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("getNVRCamerasStatuses")]
        public async Task<IActionResult> GetNVRCamerasStatuses()
        {
            Result result = new Result(true);
            try
            {
                var alerts = await _dashboardService.GetNVRCamerasStatuses();
                result.Data = alerts;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("getNvrChannels")]
        public async Task<IActionResult> GetNvrChannels()
        {
            Result result = new Result(true);
            try
            {
                var channels = await _dashboardService.GetNvrChannelsAsync();
                result.Data = channels;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("rtsplinks")]
        public async Task<IActionResult> rtsplinks()
        {
            Result result = new Result(true);
            try
            {
                var channelList = await _dashboardService.GetNVRCamerasStatuses();
                var rtspLinks = new List<string>();

                foreach (var channel in channelList.InputProxyChannelStatuses)
                {
                    string rtspUrl = $"rtsp://{_nvrSettings.Username}:{_nvrSettings.Password}@{channel.SourceInputPortDescriptor.IpAddress}/Streaming/Channels/{channel.StreamingProxyChannelIdList.StreamingProxyChannelIds[0]}";
                    rtspLinks.Add(rtspUrl);
                }
                result.Data = rtspLinks;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logging.Fatal(ex.Message);
            }
            return new JsonResult(result);

        }

        [HttpGet("getEventsGraphRecord")]
        public IActionResult GetEventsGraphRecord()
        {
            Result result = new Result(true);
            try
            {
                var graphRecord = _dashboardService.GetEventsGraphRecord();
                result.Data = graphRecord;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logging.Fatal(ex.Message);
            }
            return new JsonResult(result);

        }

        [HttpPost("getEventSummaryRecord")]
        public IActionResult getEventSummaryRecord([FromBody] int days)
        {
            Result result = new Result(true);
            try
            {
                var graphRecord = _dashboardService.GetEventSummaryChartRecord(days);
                result.Data = graphRecord;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logging.Fatal(ex.Message);
            }
            return new JsonResult(result);

        }

        [HttpGet("checkDriveCapacity")]
        public IActionResult CheckDriveCapacity()
        {
            Result result = new Result(true);
            try
            {
                var driveCapacity = _dashboardService.CheckDriveCapacity();
                result.Success = driveCapacity;
                result.Data = driveCapacity;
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
