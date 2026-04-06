using DTO.DTOs.Role;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.User
{
    public class UserAuthDTO
    {
        public string? UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailAddress { get; set; }
        public string? UserType { get; set; }
        public bool IsActive { get; set; }
        public string? Password { get; set; }
        public Nullable<DateTime> LastLoginTime { get; set; }
        public string? UserPhotoPath { get; set; }
        public int? LoginAttemptsCount { get; set; }
        public string? CurrentSessionId { get; set; }
        public RoleDTO? RolePermissions { get; set; } 
    }
}
