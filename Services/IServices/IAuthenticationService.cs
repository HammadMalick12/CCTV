using DTO.Core;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices
{
    public interface IAuthenticationService
    {
        UserContext Authenticate(UserAuthDTORequest model);
        Cs_User GetUserByEmail(string email);
        bool BlockedAccount(Cs_User model);
        bool UpdateUserStatus(Cs_User model);
        void LogoutUser(long userId);
    }
}
