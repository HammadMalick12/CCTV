using AutoMapper;
using Common;
using Common.Helper;
using DAO;
using DAO.User;
using DTO.Core;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using Entities.User;
using Microsoft.Extensions.Configuration;
using Services.IServices;


namespace Services.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IMapper _mapper;
        public IConfiguration _configuration;
        private readonly IRepository<Cs_User> _userRepository;
        private readonly IRepository<Cs_user_session_log> _userLogRepository;

        public AuthenticationService(IConfiguration configuration, IMapper mapper,
            IRepository<Cs_User> userRepository, IRepository<Cs_user_session_log> userLogRepository)
        {
            _configuration = configuration;
            _mapper = mapper;
            _userRepository = userRepository;
            _userLogRepository = userLogRepository;
        }

        public UserContext Authenticate(UserAuthDTORequest model)
        {
            UserContext uc = new UserContext();
            var userExist = _userRepository.GetList(Database.MAIN, UserDAO.IsEmailExistQuery, new { Email = model.EmailAddress }).FirstOrDefault();
            if (userExist != null)
            {
                var encryptedpass = !string.IsNullOrEmpty(model.Password) ? CryptoEngine.Encrypt(model.Password) : "";
                model.Password = encryptedpass;
                //model.UserIp = HttpContext.Connection.RemoteIpAddress?.ToString();

                var objUser = _userRepository.GetList(Database.MAIN, UserDAO.LogInQuery, new { Email = model.EmailAddress, model.Password }).FirstOrDefault();

                if (objUser != null)
                {
                    string sessionId = AddUserSessionLog(objUser.User_id,model.UserIp);
                    uc.User = _mapper.Map<Cs_User, UserAuthDTO>(objUser);

                    return uc;
                }
            }
            else
            {
                return uc;
            }
            return uc;
        }

        public Cs_User GetUserByEmail(string email)
        {
            return _userRepository.GetList(Database.MAIN, UserDAO.GetUserByEmailQuery, new { Email = email }).FirstOrDefault();

        }

        public bool BlockedAccount(Cs_User model)
        {
            bool isSuccess = true;
            if (model == null)
            {
                isSuccess = false;
                return isSuccess;
            }
            try
            {
                // update status to false to block account
                model.status = false;
                //Update the user to block
                _userRepository.Update(model);

                //send email to user and admin here
                return isSuccess;
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                isSuccess = false;
                return isSuccess;
            }
        }

        public bool UpdateUserStatus(Cs_User model)
        {
            string userStatusUpdateQuery = string.Format(UserDAO.UpdateUserStatusQuery, model.User_id, 1);
            _userRepository.ExecuteQuery(userStatusUpdateQuery);
            return true;
        }

        public string AddUserSessionLog(long userId, string userIp = "")
        {
            Guid sessionId = Guid.NewGuid();
            Cs_user_session_log data = new()
            {
                User_id = userId,
                Login_time = DateTime.Now,
                Logout_time = null,
                Session_id = sessionId.ToString(),
                Is_deleted = false,
                Ip_address = userIp
            };
            data.User_session_log_id = _userLogRepository.Insert(data);
            return data.Session_id;
        }
        public void LogoutUser(long userId)
        {

            Cs_user_session_log data = _userLogRepository.GetList(Database.MAIN, UserDAO.GetUserSessionLogByUserIdQuery, new { userId = userId }).FirstOrDefault();
            if (data != null)
            {
                data.Logout_time = DateTime.Now;
                _userLogRepository.Update(data);
            }
            string userStatusUpdateQuery = string.Format(UserDAO.UpdateUserStatusQuery, userId, 0);
            _userRepository.ExecuteQuery(userStatusUpdateQuery);
        }
    }
}
