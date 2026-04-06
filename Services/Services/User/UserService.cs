using AutoMapper;
using Common;
using Common.Helper;
using DAO;
using DAO.User;
using DocumentFormat.OpenXml.Presentation;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Services.IServices.Email;
using Services.IServices.ISmsService;
using Services.IServices.User;
using Services.Services.Email;

namespace Services.Services.User
{
    public class UserService : IUserService
    {
        private readonly IRepository<Cs_User> _UserRepository;
        private readonly IRepository<Cs_user_email_verification> _TokenVerificationRepository;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IUserActivityLog _activityLogService;
        private readonly IMapper _mapper;
        private ILogging _logger;

        public UserService(IRepository<Cs_User> UserRepository,
            IRepository<Cs_user_email_verification> TokenVerificationRepository,
            IEmailService emailService,
            ISmsService smsService,
            IUserActivityLog activityLogService,
            IMapper mapper,
            ILogging logger
            )
        {
            _UserRepository = UserRepository;
            _TokenVerificationRepository = TokenVerificationRepository;
             _emailService = emailService;
            _smsService = smsService;
            _activityLogService = activityLogService;
            _mapper = mapper;
            _logger = logger;
        }

        public UserDTO AddUpdateUpdate(UserDTO obj)
        {
            long actorId = 0;

            // Parse EncUserID to actorId if not null or empty
            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                actorId = long.Parse(obj.EncUserID);
            }

            // Check if a user with the same email already exists
            var existingUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByEmailQuery, new { Email = obj.EmailAddress }).FirstOrDefault();

            if (existingUser != null && existingUser.User_id != obj.UserId)
            {
                throw new InvalidOperationException("userAlreadyExists");
            }

            // Map UserDTO to Cs_User entity
            var userEntity = _mapper.Map<UserDTO, Cs_User>(obj);

            // Update existing user if UserId is greater than 0
            if (obj.UserId > 0)
            {
                userEntity.Updated_by = actorId;
                _UserRepository.Update(userEntity);

                // Fetch updated and actor user info
                var updatedUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = obj.UserId }).FirstOrDefault();
                var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

                string updatedUserInfo = updatedUser != null
                    ? $"{updatedUser.First_name} {updatedUser.Last_name} (ID: {updatedUser.User_id})"
                    : $"User ID {obj.UserId}";

                string actorUserInfo = actorUser != null
                    ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                    : $"User ID {actorId}";

                string details;

                if (obj.UserId == actorId)
                {
                    details = $"User '{actorUserInfo}' updated their own profile information.";
                }
                else
                {
                    details = $"User '{updatedUserInfo}' was updated by '{actorUserInfo}'.";
                }

                AddActivityLog("UpdateUser", "User Management", details, obj.EncUserID);
            }
            else
            {
                if (!string.IsNullOrEmpty(obj.Password))
                {
                    userEntity.Password = CryptoEngine.Encrypt(obj.Password);
                }
                else
                {
                    userEntity.Password = CryptoEngine.Encrypt("welcome");
                }
                // Insert a new user if UserId is 0 or less
                userEntity.Created_by = actorId;
                var token = Guid.NewGuid().ToString();
                long userId = _UserRepository.Insert(userEntity);

                //send verification email
               
                UserEmailVerificationDTO dbEntity = new UserEmailVerificationDTO()
                {
                    UserId = userId,
                    FullName = obj.FirstName+" "+obj.LastName,
                    Email = obj.EmailAddress,
                    Token= token,
                    ExpiryDate = DateTime.UtcNow.AddHours(24),
                    IsUsed = false
                };

                _emailService.SendUserVerificationEmail(dbEntity);

                var newUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = userId }).FirstOrDefault();
                var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

                string newUserInfo = newUser != null
                    ? $"{newUser.First_name} {newUser.Last_name} (ID: {newUser.User_id})"
                    : $"User ID {userId}";

                string actorUserInfo = actorUser != null
                    ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                    : $"User ID {actorId}";

                string details = $"New user '{newUserInfo}' was created by '{actorUserInfo}'.";

                AddActivityLog("CreateUser", "User Management", details, obj.EncUserID);

            }

            return obj;
        }


        /// <summary>
        /// Soft deletes a user if valid EncUserID is provided.
        /// Logs the activity with details of actor and deleted user.
        /// Throws exceptions for multi-language handling on the frontend.
        /// </summary>
        public bool DeleteUser(DeleteUserRequest obj)
        {
            // ✅ Validate EncUserID
            if (string.IsNullOrEmpty(obj.EncUserID) || !long.TryParse(obj.EncUserID, out long actorId))
                throw new ArgumentException("invalidUser"); 

            // ✅ Get the user to be deleted
            var deletedUser = _UserRepository
                .GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = obj.UserId })
                .FirstOrDefault();

            if (deletedUser == null)
                throw new InvalidOperationException("userNotFound");

            // ✅ Get actor (who performs the delete)
            var actorUser = _UserRepository
                .GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId })
                .FirstOrDefault();

            // ✅ Prepare log details
            string deletedUserInfo = $"{deletedUser.First_name} {deletedUser.Last_name}, (ID: {deletedUser.User_id})";
            string actorUserInfo = actorUser != null
                ? $"{actorUser.First_name} {actorUser.Last_name}, (ID: {actorUser.User_id})"
                : $"User ID {actorId}";

            string details = $"User '{deletedUserInfo}' was deleted by '{actorUserInfo}'.";

            // ✅ Add to activity log
            AddActivityLog("DeleteUser", "User Management", details, obj.EncUserID);

            // ✅ Execute soft delete
            string query = string.Format(UserDAO.DeleteUserQuery, obj.UserId, actorId);
            _UserRepository.ExecuteQuery(query);

            // ✅ Log the deletion
            _logger.Info($"User '{deletedUser.User_id}' has been deleted by User '{actorId}'");

            return true; 
        }


        private void AddActivityLog(string Activity, string Area, string Details, string userId)
        {
            UserActivityLogDTO objLog = new UserActivityLogDTO();
            objLog.Activity = Activity;
            objLog.Area = Area;
            objLog.Details = Details;
            objLog.EncUserID = userId;
            if (!string.IsNullOrEmpty(userId))
                _activityLogService.Add(objLog);
        }

        public IEnumerable<UserDTO> GetAllUsers()
        {
            var userList = _UserRepository.GetList(Database.MAIN, UserDAO.GetAllUsersQuery);
            return _mapper.Map<IEnumerable<Cs_User>, IEnumerable<UserDTO>>(userList);
        }

        public IEnumerable<UserDTO> GetUsersGridRecord(long UserId)
        {
            var userList = _UserRepository.GetList(Database.MAIN, UserDAO.GetUsersGridQuery, new { LoginUserId = UserId });
            return _mapper.Map<IEnumerable<Cs_User>, IEnumerable<UserDTO>>(userList);
        }

        public IEnumerable<UserDTO> LoadActiveUsers()
        {
            var userList = _UserRepository.GetList(Database.MAIN, UserDAO.GetActiveUsersQuery);
            return _mapper.Map<IEnumerable<Cs_User>, IEnumerable<UserDTO>>(userList);
        }

        public IEnumerable<UserDTO> LoadUsersSessionLogs(long userId)
        {
            var userSession = _UserRepository.GetList(Database.MAIN, UserDAO.GetUsersSessionLogsQuery, new { LoggedInUserId = userId });
            return _mapper.Map<IEnumerable<Cs_User>, IEnumerable<UserDTO>>(userSession);
        }

        public bool UpdateUserPassword(UpdateUserPasswordRequest obj)
        {
            string updatedBy = string.Empty;
            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                updatedBy = obj.EncUserID;
            }
            string encyptedPassword = CryptoEngine.Encrypt(obj.Password);
            string query = string.Format(UserDAO.UpdateUserPasswordQuery, obj.UserId, encyptedPassword, updatedBy);
            _UserRepository.ExecuteQuery(query);

            // Get actor user info (who changed their own password)
            var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = updatedBy }).FirstOrDefault();

            string actorUserInfo = actorUser != null
                ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                : $"User ID {updatedBy}";

            string details = $"User '{actorUserInfo}' changed their account password.";

            AddActivityLog("ChangePassword", "User Management", details, obj.EncUserID);

            _logger.Info($"User '{actorUserInfo}' changed their password."); // Do NOT log the actual password



            return true;
        }

        public bool UpdateUserStatus(UpdateUserStatusRequest obj)
        {
            string query = string.Format(UserDAO.UpdateUserStatusQuery, obj.UserId, obj.IsActive);
            _UserRepository.ExecuteQuery(query);
            return true;
        }

        public UserDTO GetUserById(long Id)
        {
            var user = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = Id }).FirstOrDefault();
            return _mapper.Map<Cs_User, UserDTO>(user);
        }

        public UserEmailVerificationDTO GetUserVerificationByToken(string token)
        {
            var result = _TokenVerificationRepository.GetList(Database.MAIN,
                UserEmailVerificationDAO.GetVerificaitionByToken, 
                new { Token = token }).FirstOrDefault();
            return _mapper.Map<Cs_user_email_verification,UserEmailVerificationDTO>(result);
        }

        public void UpdateUser(UserDTO userDTO)
        {
            var entityUser = _mapper.Map<UserDTO, Cs_User>(userDTO);
            _UserRepository.Update(entityUser);
        }

        public void MarkTokenUsed(string token)
        {
            _TokenVerificationRepository.ExecuteQuery(UserEmailVerificationDAO.MarkTokenUsedQuery, new { Token = token });
        }
    }
}
