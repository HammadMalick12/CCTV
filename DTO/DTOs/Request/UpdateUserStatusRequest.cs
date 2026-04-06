using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Request
{
    public class UpdateUserStatusRequest
    {
        public long UserId { get; set; }
        public bool IsActive { get; set; }
        public string? EncUserID { get; set; }
    }
}
