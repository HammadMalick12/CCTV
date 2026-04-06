using Common.Helper;
using DTO.DTOs.Settings;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.Events;
using Services.IServices.Settings;
using Services.Services.Events;
using Services.Services.Settings;

namespace CCTVSurveillance.Server.Controllers.Settings
{
    [Route("api/configurations")]
    [ApiController]
    [Authorize]
    public class SettingsConfigController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IEmailConfigService _EmailConfigService;
        private readonly ISMSConfigService _SMSConfigService;
        private readonly IBrandingConfigService _BrandingConfigService;

        public SettingsConfigController(IConfiguration configuration,
            ILogging logging,
            IEmailConfigService EmailConfigService,
            ISMSConfigService SMSConfigService,
            IBrandingConfigService brandingConfigService)
        {
            _configuration = configuration;
            _logging = logging;
            _EmailConfigService = EmailConfigService;
            _SMSConfigService = SMSConfigService;
            _BrandingConfigService = brandingConfigService;
        }

        [HttpGet("loadAllEmailConfigurations")]
        public IActionResult LoadAllEmailConfigurations()
        {
            Result result = new Result(true);
            try
            {
                var emailConfigRecord = _EmailConfigService.LoadEmailConfigurationGrid();
                result.Data = emailConfigRecord;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getEmailConfigById")]
        public IActionResult GetEmailConfigById([FromBody] EmailConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var emailConfig = _EmailConfigService.LoadEmailConfigurationById(dto.ConfigId);
                result.Data = emailConfig;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addUpdateEmailConfig")]
        public IActionResult AddUpdateEmailConfig([FromBody] EmailConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {

                bool isUpdate = dto.ConfigId > 0;
                var savedRecord = _EmailConfigService.AddUpdateEmailConfiguration(dto);
                result.Data = savedRecord;
                result.Message = isUpdate
                ? "recordUpdated"
                : "recordAdded";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = "unexpectedError";
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("deleteEmailConfig")]
        public IActionResult DeleteEmailConfig([FromBody] EmailConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var savedRecord = _EmailConfigService.DeleteEmailConfigurationById(dto);
                result.Data = savedRecord;
                result.Message = "Record deleted successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }


        [HttpGet("loadAllSMSConfigurations")]
        public IActionResult LoadAllSMSConfigurations()
        {
            Result result = new Result(true);
            try
            {
                var smsConfigRecord = _SMSConfigService.LoadSMSConfigurationGrid();
                result.Data = smsConfigRecord;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getSMSConfigById")]
        public IActionResult GetSMSConfigById([FromBody] SMSConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var emailConfig = _SMSConfigService.LoadSMSConfigurationById(dto.ConfigId);
                result.Data = emailConfig;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addUpdateSMSConfig")]
        public IActionResult AddUpdateSMSConfig([FromBody] SMSConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {

                bool isUpdate = dto.ConfigId > 0;
                var savedRecord =  _SMSConfigService.AddUpdateSMSConfiguration(dto);
                result.Data = savedRecord;
                result.Message = isUpdate
                    ? "Record updated successfully." : "Record added successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("deleteSMSConfig")]
        public IActionResult DeleteSMSConfig([FromBody] SMSConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var savedRecord = _SMSConfigService.DeleteSMSConfigurationById(dto);
                result.Data = savedRecord;
                result.Message = "Record deleted successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("loadAllBrandingConfigurations")]
        public IActionResult LoadAllBrandingConfigurations()
        {
            Result result = new Result(true);
            try
            {
                var configRecord = _BrandingConfigService.LoadBrandingConfigurationGrid();
                result.Data = configRecord;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getBrandingConfigById")]
        public IActionResult GetBrandingConfigById([FromBody] BrandingConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var config = _BrandingConfigService.LoadBrandingConfigurationById(dto.ConfigId);
                result.Data = config;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addUpdateBrandingConfig")]
        public async Task<IActionResult> AddUpdateBrandingConfig([FromForm] BrandingConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                bool isUpdate = dto.ConfigId > 0;
                var savedRecord = await _BrandingConfigService.AddUpdateBrandingConfiguration(dto);
                result.Data = savedRecord;
                result.Message = isUpdate
                    ? "Record updated successfully.": "Record added successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("deleteBrandingConfig")]
        public IActionResult DeleteBrandingConfig([FromBody] BrandingConfigurationsDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var deletedRecord = _BrandingConfigService.DeleteBrandingConfigurationById(dto);
                result.Data = deletedRecord;
                result.Message = "Record deleted successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("getActiveBrandingConfig")]
        [AllowAnonymous] // 👈 This skips authorization for this endpoint
        public IActionResult GetActiveBrandingConfig()
        {
            Result result = new Result(true);
            try
            {
                var activeBranding = _BrandingConfigService.GetDefaultBrandingConfiguration();
                result.Data = activeBranding;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);

        }

    }
}
