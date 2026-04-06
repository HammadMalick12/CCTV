using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Role
{
    public class RoleDTO : BaseDTO
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? RoleDescription { get; set; }
        public int? LandingPage { get; set; }
        public string? LandingPagePath { get; set; }
        public string? RoleCode { get; set; }

        public List<RoleRightPermissionDTO> RoleRights { get; set; } = new();
    }
}
