using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.LiveSteam
{
    public interface IFFmpegService
    {
        Task ConvertRtspToM3u8(string rtspUrl);
        void StopConversion();
    }
}
