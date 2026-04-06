using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Base
{
    public class BaseDTO
    {
        public DateTime CreateDate { get; set; }
        public long CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime UpdateDate { get; set; }
        public long UpdatedBy { get; set; }
        public string? EncUserID { get; set; }
    }
}
