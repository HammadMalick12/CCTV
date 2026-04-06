using Common;
using DAO.User;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.User
{
    public interface IUserService
    {
        public IEnumerable<UserDTO> GetAllUsers();
        public IEnumerable<UserDTO> GetUsersGridRecord(long userId);
        public bool UpdateUserStatus(UpdateUserStatusRequest obj);
        public bool UpdateUserPassword(UpdateUserPasswordRequest obj);
        public UserDTO AddUpdateUpdate(UserDTO obj);
        public bool DeleteUser(DeleteUserRequest obj);
        public IEnumerable<UserDTO> LoadActiveUsers();
        public IEnumerable<UserDTO> LoadUsersSessionLogs(long userId);
        public UserDTO GetUserById(long Id);
        public UserEmailVerificationDTO GetUserVerificationByToken(string Token);
        public void UpdateUser(UserDTO user);

        public void MarkTokenUsed(string token);
    }
}
