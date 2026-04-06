using AutoMapper;
using Common;
using Common.Email;
using Common.Helper;
using Common.Template;
using DAO;
using DAO.Settings;
using DAO.User;
using DTO.DTOs.Common;
using DTO.DTOs.Events;
using DTO.DTOs.NVR;
using DTO.DTOs.User;
using Entities.NotificationLog;
using Entities.Settings;
using Entities.User;
using Logging;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using Services.IServices.Email;
using Services.IServices.ISmsService;
using Services.Services.SmsService;
using System.Text;

namespace Services.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailConfiguration _emailConfiguration;
        private readonly IRepository<cs_email_configurations> _emailConfigRepository;

        private readonly ILogging _logging;
        private readonly IMapper _mapper;
        private readonly IRepository<Cs_notification_log> _Notificationrepository;
        private readonly IRepository<Cs_User> _UserRespository;
        private readonly IRepository<Cs_user_email_verification> _UserEmailVerificationRepository;
        public IConfiguration _configuration;
        private readonly ISmsService _sMSService;
        private readonly WebSettings _webSettings;
        public EmailService(ILogging logging, IConfiguration configuration, 
            IOptions<EmailConfiguration> emailConfiguration,
            IRepository<cs_email_configurations> emailConfigRepository,
            IMapper mapper,
            IRepository<Cs_notification_log> Notificationrepository,
            IRepository<Cs_User> UserRespository,
             IRepository<Cs_user_email_verification> UserEmailVerificationRepository,
            ISmsService sMSService,IOptions<WebSettings> webSettings)
        {
            _emailConfiguration = emailConfiguration.Value;
            _emailConfigRepository = emailConfigRepository;
            _Notificationrepository = Notificationrepository;
            _UserRespository = UserRespository;
            _UserEmailVerificationRepository = UserEmailVerificationRepository;
            _sMSService = sMSService;
            _logging = logging;
            _mapper = mapper;
            _configuration = configuration;
            _webSettings = webSettings.Value;
        }

        public bool Send(string to, string subject, string html,int NotificationId = 0)
        {
            bool isSend = true;
            var config = LoadEmailConfig();
            try
            {
                string toEmail = string.Empty;
                if (config.SendEmailEnable == false)
                {
                    _logging.Info($"Method: EmailService: Message: Email sending stopped, Email not sent to {to}");
                    return false;
                }
                toEmail = string.IsNullOrEmpty(config.ConfigEmail) ? to : config.ConfigEmail;
                // create message
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(config.EmailFrom));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;
                var builder = new BodyBuilder
                {
                    HtmlBody = html
                };


                email.Body = builder.ToMessageBody();


                // send email
                var smtp = new MailKit.Net.Smtp.SmtpClient();
                smtp.Connect(config.SmtpHost, config.SmtpPort, SecureSocketOptions.Auto);

                var emailPassword = CryptoEngine.Decrypt(config.SmtpPass);
                smtp.Authenticate(config.SmtpUser, emailPassword);
                smtp.Send(email);
                smtp.Disconnect(true);
                _logging.Info($"Method:EmailService.Send Message: Email sent to {toEmail} with subject:{subject}");
                if (NotificationId == 0)
                {
                    try
                    {

                        _Notificationrepository.Insert(new Cs_notification_log
                        {
                            Notification_type = "Email",
                            Email = toEmail,
                            Subject = subject,
                            Message = html,
                            Status = "sent",
                            Sent_date = DateTime.Now
                        });
                    }
                    catch (Exception Logex)
                    {
                        _logging.Fatal($"Error Saving email sending logs to DB Exception:{Logex.Message}");
                    }
                }
                return isSend;
            }
            catch (System.Exception ex)
            {
                _logging.Fatal($"Method:EmailService.Send Message: Email sending failed Email: {to} subject:{subject} Exception: {ex.ToString()}");
                isSend = false;
                if (NotificationId == 0)
                {
                    try
                    {
                        _logging.Fatal(ex.ToString());
                        isSend = false;
                        _Notificationrepository.Insert(new Cs_notification_log
                        {
                            Notification_type = "Email",
                            Email = to,
                            Subject = subject,
                            Message = html,
                            Status = "failed",
                            Error = ex.Message.ToString(),
                            Sent_date = DateTime.Now
                        });
                    }
                    catch (Exception Logex)
                    {
                        _logging.Fatal($"Error Saving email sending logs to DB Exception:{Logex.Message}");
                    }
                }
                return isSend;
            }
        }

        private EmailConfiguration LoadEmailConfig()
        {
            try
            {
                var dbConfig = _emailConfigRepository
                    .GetList(Database.MAIN,EmailConfigurationsDAO.GetDefaultEmailConfiguration)
                    .FirstOrDefault();

                if (dbConfig != null)
                {
                    return new EmailConfiguration
                    {
                        EmailFrom = dbConfig.Email_from,
                        SmtpHost = dbConfig.Smtp_host,
                        SmtpPort = dbConfig.Smtp_port,
                        SmtpUser = dbConfig.Smtp_user,
                        SmtpPass = dbConfig.Smtp_pass,
                        SendEmailEnable = dbConfig.Send_email_enable,
                        AdminEmail = dbConfig.Admin_email,
                        ConfigEmail = dbConfig.Config_email
                    };
                }
            }
            catch (Exception ex)
            {
                _logging.Error($"Error loading Email Config from DB: {ex.Message}");
            }

            // fallback to appsetting.json
            return _emailConfiguration;
        }

        public async Task<bool> EmailNotification(EmailNotification emailNotification)
        {
            string subject = emailNotification.EmailSubject;
            string toEmail = emailNotification.UserEmail;
            return Send(
                to: toEmail,
                subject: subject,
                html: $@"{emailNotification.HtmlContent}",
                NotificationId: emailNotification.NotificationId
            );
        }

        public void SendUserVerificationEmail(UserEmailVerificationDTO userEmailVerificationDTO)
        {
            Task.Run(async () =>
            {
                if (!string.IsNullOrEmpty(userEmailVerificationDTO.Email))
                {
                    string verificationLink = $"{_webSettings.websiteUrl}reset-password?token={userEmailVerificationDTO.Token}";

                    string subPath = EmailTemplates.UserVerificationEmailTemplate;
                    string htmlFilePath = $"{_webSettings.BasePath}{subPath}";
                    string htmlContent = await File.ReadAllTextAsync(htmlFilePath);
                    string modifiedHtmlContent = htmlContent
                    .Replace("[RecipientName]", userEmailVerificationDTO.FullName)
                    .Replace("[VerificationLink]", verificationLink)
                    .Replace("[CurrentYear]", DateTime.Now.Year.ToString())
                    .Replace("[websiteUrl]", _webSettings.websiteUrl);
                    await EmailNotification(new EmailNotification
                    {
                        EmailSubject = "Email Verification - Action Required",
                        UserEmail = userEmailVerificationDTO.Email,
                        HtmlContent = modifiedHtmlContent
                    });

                    _UserEmailVerificationRepository.Insert(_mapper.Map<UserEmailVerificationDTO,Cs_user_email_verification>(userEmailVerificationDTO));

                }
            });
        }

        public void SendNotificationOnHighAlerts(EventsDTO obj)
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
                        .Replace("[RecipientName]", isAlertUserList.First_name + " " + isAlertUserList.Last_name)
                        .Replace("[EventType]", Utility.GetEventType(obj.EventType))
                        .Replace("[EventDate]",Utility.ConvertToLocalDateTime(DateTime.Now))
                        .Replace("[EventLocation]", obj.ChannelName).Replace("[EventDescription]", obj.EventNotes)
                        .Replace("[websiteUrl]", _webSettings.websiteUrl);
                        await EmailNotification(new EmailNotification
                        {
                            EmailSubject = "Security Alert: Suspicious Activity Detected",
                            UserEmail = isAlertUserList.Email_address,
                            HtmlContent = modifiedHtmlContent
                        });

                    }
                    if (!string.IsNullOrEmpty(isAlertUserList.Phone))
                    {
                        string subPathSMS = SMSTemplates.SecurityAlertSMSTemplate;
                        string smsFilePath = $"{_webSettings.BasePath}{subPathSMS}";
                        string SMSContent = File.ReadAllText(smsFilePath);
                        string modifiedSMSContent = SMSContent.Replace("[EventType]", Utility.GetEventType(obj.EventType)).Replace("[Location]", obj.ChannelName).Replace("[Timestamp]", Utility.ConvertToLocalDateTime(DateTime.Now)).Replace("[staffNotes]", obj.EventNotes);
                        _sMSService.SendViaAndroidGateway(isAlertUserList.Phone, modifiedSMSContent, 0);
                    }

                }
            });
        }

        public async Task SendNotificationOnCamerasAlert(List<CamerasDTO> offlineCameras)
        {
            var alertUsers = _UserRespository.GetList(Database.MAIN, UserDAO.GetIsAlertUsers);
            if (alertUsers == null || !alertUsers.Any() || offlineCameras == null || !offlineCameras.Any()) return;

            // Load templates once
            string emailTemplatePath = Path.Combine(_webSettings.BasePath, EmailTemplates.CamerasAlertEmailTemplate);
            string smsTemplatePath = Path.Combine(_webSettings.BasePath, SMSTemplates.CamerasAlertSMSTemplate);

            string emailTemplate = await File.ReadAllTextAsync(emailTemplatePath);
            string smsTemplate = await File.ReadAllTextAsync(smsTemplatePath);

            // Prepare HTML rows for email
            string cameraRows = string.Join(Environment.NewLine, offlineCameras.Select(camera => $@"
<tr>
    <td>{camera.CameraName}</td>
    <td>{camera.Location}</td>
    <td>{camera.LastOnline:yyyy-MM-dd HH:mm:ss}</td>
</tr>"));

            foreach (var user in alertUsers)
            {
                // Send Email
                if (!string.IsNullOrWhiteSpace(user.Email_address))
                {
                    string emailContent = emailTemplate
                        .Replace("[RecipientName]", user.First_name ?? "Admin")
                        .Replace("[CurrentYear]", DateTime.Now.Year.ToString())
                        .Replace("[CameraRows]", cameraRows)
                        .Replace("[websiteUrl]", _webSettings.websiteUrl);

                    await EmailNotification(new EmailNotification
                    {
                        EmailSubject = "Offline Cameras Alert",
                        UserEmail = user.Email_address,
                        HtmlContent = emailContent
                    });
                }

                // Send SMS for each camera
                if (!string.IsNullOrWhiteSpace(user.Phone))
                {
                    foreach (var camera in offlineCameras)
                    {
                        string smsContent = smsTemplate
                            .Replace("[CameraName]", camera.CameraName)
                            .Replace("[Location]", camera.Location)
                            .Replace("[Timestamp]", Utility.ConvertToLocalDateTime(DateTime.Now))
                            .Replace("[LastOnlineTime]", Utility.ConvertToLocalDateTime(camera.LastOnline));

                        await _sMSService.SendViaAndroidGateway(user.Phone, smsContent, 0);
                    }
                }
            }
        }

    }
}
