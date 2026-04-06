using Common.Email;
using DTO.DTOs.Events;
using DTO.DTOs.NVR;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Email
{
    public interface IEmailService
    {
        public Task<bool> EmailNotification(EmailNotification emailNotification);
        public void SendUserVerificationEmail(UserEmailVerificationDTO userEmailVerificationDTO);
        public void SendNotificationOnHighAlerts(EventsDTO obj);
        public Task SendNotificationOnCamerasAlert(List<CamerasDTO> obj);
    }
}
