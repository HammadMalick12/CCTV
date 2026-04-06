using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Role
{
    public class RoleRightPermissionDTO : BaseDTO
    {
        public long RoleAccessRightId { get; set; }
        public long RightId { get; set; }
        public string? RightLabel { get; set; }
        public string? RightName { get; set; }
        public int SortOrder { get; set; }
        public long RoleId { get; set; }
        public byte? PermissionCode { get; set; }
    }
}
