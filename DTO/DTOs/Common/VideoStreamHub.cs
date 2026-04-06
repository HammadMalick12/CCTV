using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class VideoStreamHub : Hub
    {
        public async Task StreamVideo(string rtspUrl)
        {
            // Implement logic to stream video here (like starting FFmpeg or passing frames)
        }
    }
}
