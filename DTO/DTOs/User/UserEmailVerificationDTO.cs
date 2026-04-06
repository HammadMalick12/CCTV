using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.User
{
    public class UserEmailVerificationDTO
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string FullName {  get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
    }
}
