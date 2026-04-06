using Common.Email;
using Common.Helper;
using Common.SMS;
using DTO.DTOs.Request;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.Email;
using Services.IServices.ISmsService;

namespace CCTVSurveillance.Server.Controllers.Notification
{
    [Route("api/notification/")]
    [ApiController]
    //[Authorize]
    public class NotificationController : Controller
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        public NotificationController(IConfiguration configuration,
            ILogging logging,
            IEmailService emailService,
            ISmsService smsService)
        {
            _configuration = configuration;
            _logging = logging;
            _emailService = emailService;
            _smsService = smsService;
        }

        [HttpPost("sendEmail")]
        public async Task<IActionResult> SendEmailNotification([FromBody] EmailNotification model)
        {
            var result = new Result(true);
            try
            {
                bool isSent = await _emailService.EmailNotification(model);

                result.Message = isSent ? "Email sent successfully" : "Failed to send email";
                result.Success = isSent;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = "Error sending email.";
                _logging.Log($"Exception in SendEmailNotification, Error: {exc.Message}");
            }

            return Json(result);
        }

        [HttpPost("sendSMS")]
        public IActionResult SendSMS([FromBody] SMSNotification model)
        {
            var result = new Result(true);

            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.CellNumber) || string.IsNullOrWhiteSpace(model.Message))
                {
                    result.Success = false;
                    result.Message = "Invalid SMS request data.";
                    return Json(result);
                }

                bool isSent = _smsService.Send(model.CellNumber, model.Message,14);

                result.Message = isSent ? "SMS sent successfully" : "Failed to send SMS";
                result.Success = isSent;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = "Error sending SMS.";
                _logging.Log($"Exception in SendSMS, Error: {exc.Message}");
            }

            return Json(result);
        }

        [HttpPost("sendViaAndroidGateway")]
        public async Task<IActionResult> SendViaAndroidGateway([FromBody] SMSNotification model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.CellNumber) || string.IsNullOrWhiteSpace(model.Message))
            {
                return Json(new Result(false) { Message = "Invalid SMS request data." });
            }

            try
            {
                bool isSent = await _smsService.SendViaAndroidGateway(model.CellNumber, model.Message, 14);

                return Json(new Result(isSent)
                {
                    Message = isSent ? "SMS sent successfully" : "Failed to send SMS"
                });
            }
            catch (Exception ex)
            {
                _logging.Log($"Exception in SendViaAndroidGateway: {ex.Message}");
                return Json(new Result(false) { Message = "Error sending SMS." });
            }
        }


    }
}
