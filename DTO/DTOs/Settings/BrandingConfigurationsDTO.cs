using DTO.DTOs.Base;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Settings
{
    public class BrandingConfigurationsDTO : BaseDTO
    {
        public long ConfigId { get; set; }
        public string? AppName { get; set; }
        public string? TagLine { get; set; }
        public string? BrandColor { get; set; }
        public string? LogoUrl { get; set; }
        public string? FaviconUrl { get; set; }
        public IFormFile? Logo { get; set; }
        public IFormFile? Favicon { get; set; }
        public string? FooterText { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }
}
