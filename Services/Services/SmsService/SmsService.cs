using Common;
using Common.SMS;
using DAO;
using DAO.Settings;
using Entities.NotificationLog;
using Entities.Settings;
using Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Services.IServices.ISmsService;
using System.Net.Http;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Services.Services.SmsService
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly SMSConfiguration _smsConfig;
        private readonly IRepository<Cs_notification_log> _notificationLogRepository;
        private readonly IRepository<Cs_sms_configurations> _smsConfigRepository;

        public SmsService(
            IConfiguration configuration,
            ILogging logging,
            IOptions<SMSConfiguration> smsConfig,
            IRepository<Cs_notification_log> notificationLogRepository,
            IRepository<Cs_sms_configurations> smsConfigRepository)
        {
            _configuration = configuration;
            _logging = logging;
            _smsConfig = smsConfig.Value;
            _notificationLogRepository = notificationLogRepository;
            _smsConfigRepository = smsConfigRepository;
        }

        public bool Send(string cellNumber, string smsText, int notificationId = 0)
        {
            try
            {
                var config = LoadSMSConfig();

                if (config.SendSMSEnable == false)
                {
                    _logging.Info($"SMS sending disabled. SMS not sent to {cellNumber}");
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(config.TO_NO))
                    cellNumber = config.TO_NO;

                if (string.IsNullOrWhiteSpace(cellNumber))
                {
                    _logging.Error("SMS sending failed: Cell number is empty.");
                    return false;
                }

                TwilioClient.Init(config.ACCOUNT_SID, config.ACCOUNT_PASSWORD);

                var messageResponse = MessageResource.Create(
                    body: smsText,
                    from: new PhoneNumber(config.FROM_NO),
                    to: new PhoneNumber(cellNumber));

                bool isSuccess = messageResponse.ErrorCode == null;
                _logging.Info($"SMS sent to {cellNumber}. Status: {messageResponse.Status}");

                if (notificationId == 0)
                    LogSmsToDatabase(cellNumber, smsText, isSuccess, isSuccess ? null : "Failed");

                return isSuccess;
            }
            catch (Exception ex)
            {
                _logging.Error($"Failed to send SMS to {cellNumber}: {ex.Message}");

                if (notificationId == 0)
                    LogSmsToDatabase(cellNumber, smsText, false, ex.Message);

                return false;
            }
        }

        public async Task<bool> SendViaAndroidGateway(string cellNumber, string smsText, int notificationId = 0)
        {
            try
            {
                var config = LoadSMSConfig();

                if (config.SendSMSEnable==false)
                {
                    _logging.Info($"SMS sending disabled. SMS not sent to {cellNumber}");
                    return false;
                }

                string url = $"http://{config.IPAddress}:{config.Port}/?number={Uri.EscapeDataString(cellNumber)}&message={Uri.EscapeDataString(smsText)}";

                using var client = new HttpClient();
                var response = await client.GetAsync(url);
                string result = await response.Content.ReadAsStringAsync();

                bool isSuccess = result.Contains("✅");
                _logging.Info($"SMS Gateway Response: {result}");

                if (notificationId == 0)
                    LogSmsToDatabase(cellNumber, smsText, isSuccess, isSuccess ? null : result);

                return isSuccess;
            }
            catch (Exception ex)
            {
                _logging.Error($"Exception while sending SMS to {cellNumber}: {ex.Message}");

                if (notificationId == 0)
                    LogSmsToDatabase(cellNumber, smsText, false, ex.Message);

                return false;
            }
        }

        private void LogSmsToDatabase(string phone, string message, bool success, string? error)
        {
            try
            {
                _notificationLogRepository.Insert(new Cs_notification_log
                {
                    Notification_type = "SMS",
                    Phone = phone,
                    Message = message,
                    Status = success ? "sent" : "failed",
                    Error = error,
                    Sent_date = DateTime.Now
                });
            }
            catch (Exception logEx)
            {
                _logging.Error($"Error saving SMS logs: {logEx.Message}");
            }
        }

        private SMSConfiguration LoadSMSConfig()
        {
            try
            {
                var dbConfig = _smsConfigRepository
                    .GetList(Database.MAIN, SMSConfigurationsDAO.GetDefaultSMSConfiguration)
                    .FirstOrDefault();

                if (dbConfig != null)
                {
                    return new SMSConfiguration
                    {
                        ACCOUNT_SID = dbConfig.Account_sid,
                        ACCOUNT_PASSWORD = dbConfig.Account_password,
                        FROM_NO = dbConfig.From_no,
                        COUNTRYCODE = dbConfig.Country_code,
                        IPAddress = dbConfig.Ip_address,
                        Port = dbConfig.Port,
                        SendSMSEnable = dbConfig.Send_sms_enable
                    };
                }
            }
            catch (Exception ex)
            {
                _logging.Error($"Error loading SMS Config from DB: {ex.Message}");
            }

            return _smsConfig;
        }
    }
}
