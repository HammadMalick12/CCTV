using Common.Helper;
using DTO.DTOs.Common;
using DTO.DTOs.Request;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.User;
using Services.Services.User;

namespace CCTVSurveillance.Server.Controllers.User
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class ActivityHistoryController : ControllerBase
    {
        private readonly IUserActivityLog _userActivityService;
        private readonly ILogging _logging;
        IConfiguration _configuration;

        public ActivityHistoryController(IUserActivityLog userActivityService,
           ILogging logging,
           IConfiguration configuration)
        {
            _userActivityService = userActivityService;
            _logging = logging;
            _configuration = configuration;
        }

        [HttpPost("loadActivityHistory")]
        public IActionResult LoadActivityHistory([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var data = _userActivityService.GetActivityLogHistory(obj);
                result.Data = data;
                result.Message = "User activity history loaded successfully.";
                _logging.Info("User activity history loaded.");
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = "Failed to load user activity history.";
                _logging.Error("Error loading user activity history: " + exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("exportActivityLogs")]
        public IActionResult ExportActivityLogs([FromBody] PaginationParamsDTO obj)
        {
            Result result = new Result(true);

            var paginatedData = _userActivityService.GetActivityLogHistory(obj);

            if (paginatedData == null || !paginatedData.ActivityLogs?.Any() == true)
            {
                result.Success = false;
                result.Message = "No activity records found to export.";
                return Ok(result);
            }

            string fileUrl = _userActivityService.ExportActivityLogs(paginatedData.ActivityLogs);

            if (string.IsNullOrEmpty(fileUrl))
            {
                result.Success = false;
                result.Message = "Failed to export the activity log record.";
                return Ok(result);
            }

            result.Data = fileUrl;
            result.Message = "Export successful.";
            return Ok(result);
        }

    }
}
