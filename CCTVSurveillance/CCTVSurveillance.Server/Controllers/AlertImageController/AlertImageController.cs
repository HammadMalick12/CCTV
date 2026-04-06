using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Common.NVR;
using Logging;
using System.IO;
using DTO.DTOs.Common;

[ApiController]
[Route("api/[controller]")]
public class AlertImageController : ControllerBase
{
    private readonly WebSettings _webSettings;
    private readonly ILogging _logger;

    public AlertImageController(IOptions<WebSettings> webSettings, ILogging logger)
    {
        _webSettings = webSettings.Value;
        _logger = logger;
    }

    [HttpGet("getImage/{*imagePath}")]
    public IActionResult GetImage(string imagePath)
    {
        _logger.Info($"GET Image request: {imagePath}");

        try
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                _logger.Error("Image path is null or empty");
                return BadRequest("Image path is required");
            }

            if (imagePath.StartsWith("/"))
                imagePath = imagePath.TrimStart('/');

            // Normalize path separators
            var normalizedPath = imagePath.Replace("/", Path.DirectorySeparatorChar.ToString())
                                          .Replace("\\", Path.DirectorySeparatorChar.ToString());

            // Combine with configured base path
            var fullPath = Path.Combine(_webSettings.BasePath, normalizedPath);

            _logger.Info($"Resolved full path: {fullPath}");

            if (!System.IO.File.Exists(fullPath))
            {
                _logger.Error($"File not found: {fullPath}");
                return NotFound();
            }

            string contentType = GetContentType(fullPath);

            _logger.Info($"Serving file: {fullPath} as {contentType}");

            //  Stream file directly instead of loading into memory
            return PhysicalFile(fullPath, contentType);
        }
        catch (Exception ex)
        {
            _logger.Error($"ERROR in GetImage: {ex}");
            return StatusCode(500, "Internal server error");
        }
    }

    private string GetContentType(string filePath)
    {
        return Path.GetExtension(filePath).ToLower() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            _ => "application/octet-stream"
        };
    }
}
