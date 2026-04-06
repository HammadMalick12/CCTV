using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.User
{
    public class UserDTO : BaseDTO
    {
        public long UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Cnic { get; set; }
        public string ServiceNumber { get; set; }
        public string UserType { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string Password { get; set; }
        public Nullable<DateTime> LastLoginTime { get; set; }
        public string? UserPhotoPath { get; set; }
        public bool IsActive { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public bool Status { get; set; }
        public string? Phone { get; set; }
        public bool IsNotificationEnable { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string? IpAddress { get; set; }
    }
}
