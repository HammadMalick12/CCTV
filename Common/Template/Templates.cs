using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Template
{
    public struct EmailTemplates
    {
        public const string SecurityAlertEmailTemplate = $@"\Documents\EmailTemplates\Security_Alert_Email.html";
        public const string UserVerificationEmailTemplate = $@"\Documents\EmailTemplates\User_EmailVerification_Email.html";
        public const string CamerasAlertEmailTemplate = $@"\Documents\EmailTemplates\Camera_Alert_Email.html";

    }
    public struct SMSTemplates
    {
        public const string SecurityAlertSMSTemplate = $@"\Documents\MessageTemplates\Security_Alert_SMS.txt";
        public const string CamerasAlertSMSTemplate = $@"\Documents\MessageTemplates\Camera_Alert_SMS.txt";

    }
}
