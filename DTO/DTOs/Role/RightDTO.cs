using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Role
{
    public class RightDTO: BaseDTO
    {
        public long RightId { get; set; }
        public long ParentRightId { get; set; } = 0;
        public string RightName { get; set; } = string.Empty;
        public string? RightDescription { get; set; }
        public string? RightLabel { get; set; }
        public int? SortOrder { get; set; }
        public string? Category { get; set; }
    }
}
