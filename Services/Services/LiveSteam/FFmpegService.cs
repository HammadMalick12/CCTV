using DTO.DTOs.Common;
using Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Services.IServices.LiveSteam;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Services.Services.LiveSteam
{
    public class FFmpegService : IFFmpegService
    {
        private static Process _ffmpegProcess;
        private readonly ILogging _logger;
        private readonly IConfiguration _configuration;
        private readonly WebSettings _webSettings;

        public FFmpegService(IConfiguration configuration, ILogging logger,IOptions<WebSettings> webSettings)
        {
            _logger = logger;
            _configuration = configuration;
            _webSettings = webSettings.Value;
        }

        public async Task ConvertRtspToM3u8(string rtspUrl)
        {

            // Ensure the output directory exists
            string outputDirectory = Path.Combine(_webSettings.BasePath, "Documents/streams");
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
                _logger.Info("Created output directory.");
            }

            var ffmpegArgs = $"-i rtsp://admin:A1Global@192.168.1.25:554/Streaming/Channels/101 " +
                             "-c:v libx264 -preset veryfast -f hls " +
                             "-hls_time 2 -hls_list_size 5 -hls_flags delete_segments " +
                             $"{outputDirectory}/cam1.m3u8";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = ffmpegArgs,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            _ = Task.Run(() =>
            {
                while (!process.StandardError.EndOfStream)
                {
                    var line = process.StandardError.ReadLine();
                    Console.WriteLine("[FFmpeg] " + line);
                }
            });

            await Task.CompletedTask;
            //try
            //{
            //    // Check if the RTSP URL has changed and stop the existing process if needed
            //    if (_ffmpegProcess != null && !_ffmpegProcess.HasExited)
            //    {
            //        _logger.Info("RTSP URL changed, stopping current conversion process.");
            //        StopConversion();  // Stop the current process before starting a new one
            //    }

            //    // Ensure the output directory exists
            //    string outputDirectory = Path.Combine(_webSettings.BasePath, "Documents/streams");
            //    if (!Directory.Exists(outputDirectory))
            //    {
            //        Directory.CreateDirectory(outputDirectory);
            //        _logger.Info("Created output directory.");
            //    }

            //    // Construct the FFmpeg command with the new RTSP URL
            //    var command = $"-rtsp_transport tcp -i \"{rtspUrl}\" -c:v copy -c:a aac -strict experimental -f hls -hls_time 2 -hls_list_size 3 -hls_flags delete_segments \"{Path.Combine(outputDirectory, "output.m3u8")}\"";

            //    // Only start the process if it's not already running
            //    if (_ffmpegProcess == null || _ffmpegProcess.HasExited)
            //    {
            //        _ffmpegProcess = new Process
            //        {
            //            StartInfo = new ProcessStartInfo
            //            {
            //                FileName = "C:\\ffmpeg\\ffmpeg.exe",   // FFmpeg executable path
            //                Arguments = command,   // The command to run
            //                UseShellExecute = false,
            //                RedirectStandardOutput = true,
            //                RedirectStandardError = true,
            //                CreateNoWindow = true
            //            }
            //        };

            //        // Asynchronously read the output and error streams
            //        _ffmpegProcess.OutputDataReceived += (sender, args) =>
            //        {
            //            if (args.Data != null)
            //            {
            //                _logger.Info("FFmpeg Output: " + args.Data); // Log output
            //            }
            //        };

            //        _ffmpegProcess.ErrorDataReceived += (sender, args) =>
            //        {
            //            if (args.Data != null)
            //            {
            //                _logger.Error("FFmpeg Error: " + args.Data); // Log errors
            //            }
            //        };

            //        // Start the FFmpeg process in the background (asynchronously)
            //        Task.Run(() =>
            //        {
            //            try
            //            {
            //                _ffmpegProcess.Start();
            //                _ffmpegProcess.BeginOutputReadLine();
            //                _ffmpegProcess.BeginErrorReadLine();

            //                // Wait until FFmpeg finishes
            //                _ffmpegProcess.WaitForExit();
            //            }
            //            catch (Exception ex)
            //            {
            //                _logger.Fatal($"Error during RTSP to HLS conversion: {ex.Message}");
            //            }
            //        });

            //        _logger.Info($"Conversion started for RTSP URL: {rtspUrl}");
            //    }
            //    else
            //    {
            //        _logger.Info("An FFmpeg process is already running.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _logger.Fatal($"Error initializing RTSP to HLS conversion: {ex.Message}");
            //}
        }


        public void StopConversion()
        {
            try
            {
                // Clean up the .m3u8 and .ts files in the specified directory
                string directoryPath = Path.Combine(_webSettings.BasePath, "Documents/streams");
                if (Directory.Exists(directoryPath))
                {
                    // Use asynchronous file deletion for better performance
                    var filesToDelete = Directory.EnumerateFiles(directoryPath, "*.m3u8")
                                                 .Concat(Directory.EnumerateFiles(directoryPath, "*.ts"));

                    foreach (var file in filesToDelete)
                    {
                        try
                        {
                            File.Delete(file);
                            _logger.Info($"Deleted file: {file}");
                        }
                        catch (Exception ex)
                        {
                            _logger.Log($"Error deleting file {file}: {ex.Message}");
                        }
                    }
                }

                // Kill the FFmpeg process if it's still running
                if (_ffmpegProcess != null && !_ffmpegProcess.HasExited)
                {
                    _ffmpegProcess.Kill();
                    _ffmpegProcess.WaitForExit();
                    _logger.Info("FFmpeg process stopped successfully.");
                }
                else
                {
                    _logger.Info("No running FFmpeg process to stop.");
                }
            }
            catch (Exception ex)
            {
                _logger.Fatal($"Error during conversion stop: {ex.Message}");
            }
        }
    }
}
