using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string data)
        {
            await Clients.All.SendAsync("EventNotification", data);
            await Clients.All.SendAsync("ServiceStatus", data);
            await Clients.All.SendAsync("CameraStatus", data);
        }
    }
}
