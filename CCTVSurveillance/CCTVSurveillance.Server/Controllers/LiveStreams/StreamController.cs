using Common.Helper;
using DTO.DTOs.Request;
using Logging;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.Events;
using Services.IServices.LiveSteam;
using Services.Services.Events;
using System.Diagnostics;
using Twilio.Rest.Trunking.V1;

namespace CCTVSurveillance.Server.Controllers.LiveStreams
{
    [Route("api/stream")]
    [ApiController]
    public class StreamController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IFFmpegService _ffmpegService;
        public StreamController(IConfiguration configuration, ILogging logging, IFFmpegService ffmpegService)
        {
            _configuration = configuration;
            _logging = logging;
            _ffmpegService = ffmpegService;
        }

        [HttpGet("livestream/{cameraId}")]
        public IActionResult Stream(int cameraId)
        {
            var rtspUrls = new Dictionary<int, string>
        {
            { 1, "rtsp://admin:A1Global@192.168.1.64/Streaming/Channels/101" },
            { 2, "rtsp://admin:A1Global@192.168.1.2/Streaming/Channels/102" },
            { 3, "rtsp://admin:A1Global@192.168.1.3/Streaming/Channels/201" },
            // Add as needed
        };

            if (!rtspUrls.TryGetValue(cameraId, out var streamUrl))
                return NotFound();

            var psi = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-i {streamUrl} -f mjpeg -q 1 -r 10 -",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var ffmpeg = Process.Start(psi);
            return File(ffmpeg.StandardOutput.BaseStream, "multipart/x-mixed-replace; boundary=ffserver");
        }

        [HttpPost("convert")]
        public async Task<IActionResult> ConvertRtspToM3u8([FromBody] StreamConvertionRequest obj)
        {
            Result result = new Result(true);
            try
            {
                await _ffmpegService.ConvertRtspToM3u8(obj.rtspUrl);
                result.Success = true;
                result.Message = "Conversion Started";
                result.Data = "Documents/streams/output.m3u8";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }


        [HttpPost("stop")]
        public IActionResult StopRtspToM3u8()
        {

            Result result = new Result(true);
            try
            {
                _ffmpegService.StopConversion();
                result.Success = true;
                result.Message = "Conversion stopped.";
                result.Data = "";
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
