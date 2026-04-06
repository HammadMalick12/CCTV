using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.User
{
    public interface IUserVerificationService
    {
        public void SendUserEmailVerificationEmail(UserEmailVerificationDTO userEmailVerificationDTO);
    }
}
