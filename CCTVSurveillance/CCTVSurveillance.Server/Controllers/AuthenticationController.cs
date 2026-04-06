using Common.Email;
using Common.Helper;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.IServices;
using Services.IServices.Role;
using Services.IServices.User;
using Services.Services.Role;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CCTVSurveillance.Server.Controllers
{
    [Route("api/auth/")]
    [ApiController]
    public class AuthenticationController : Controller
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IAuthenticationService _authenticationService;
        private readonly IRoleService _roleService;
        private readonly IUserActivityLog _activityLogService;
        private readonly JwtConfiguration _JwtConfiguration;

        public AuthenticationController(IConfiguration configuration, 
            ILogging logging, 
            IAuthenticationService authenticationService,
            IRoleService roleService,
            IUserActivityLog activityLogService,
            IOptions<JwtConfiguration> jwtConfiguration)
        {
            _configuration = configuration;
            _logging = logging;
            _authenticationService = authenticationService;
            _roleService = roleService;
            _activityLogService = activityLogService;
            _JwtConfiguration = jwtConfiguration.Value;
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate([FromBody] UserAuthDTORequest model)
        {
            string decPass = CryptoEngine.Encrypt("welcome");
            Result result = new Result(true);
            string userIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            try
            {
                _logging.Log("Authentication Start");
                _logging.Info($"Authenticating => Email: {model.EmailAddress}");

                var user = _authenticationService.GetUserByEmail(model.EmailAddress);

                if (user == null)
                {
                    return AuthenticationFailed(result, model.EmailAddress, "The provided credentials are incorrect.");
                }

                if (!user.Is_email_confirmed)
                {
                    return AuthenticationFailed(result, model.EmailAddress, "Your email is not confirmed. Please contact support.");
                }

                if (!user.status)
                {
                    return AuthenticationFailed(result, model.EmailAddress, "Your account is not active. Please contact support.");
                }

                model.UserIp = userIpAddress;

                var authenticated = _authenticationService.Authenticate(model);

                if (authenticated?.User != null)
                {
                    _logging.Info($"Authenticated => Email: {model.EmailAddress}");

                    authenticated.AuthToken = GenerateJwtToken(authenticated.User);

                    // Update user login status 
                    // is_active = true -> user is login
                    // is_active = false -> user is offline
                    user.Is_active = true;
                    _authenticationService.UpdateUserStatus(user);

                    // 🔥 Fetch and assign user permissions
                    var permissions = _roleService.GetRoleById(user.Role_id);
                    authenticated.User.RolePermissions = permissions;

                    // ✅ Add Audit Log with Timestamp
                    var actorInfo = $"{user.First_name} {user.Last_name} (ID: {user.User_id})";
                    var loginTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // or use .Now for local time
                    string details = $"User '{actorInfo}' logged in at {loginTime} from IP: {userIpAddress}.";

                    _activityLogService.Add(new UserActivityLogDTO
                    {
                        Activity = "Login",
                        Area = "Authentication",
                        Details = details,
                        EncUserID = user.User_id.ToString()
                    });

                    result.Data = authenticated;
                }
                else
                {
                    if (model.LoginAttemptsCount.HasValue && model.LoginAttemptsCount > 3)
                    {
                        _authenticationService.BlockedAccount(user);
                        return AuthenticationFailed(result, model.EmailAddress, "Your account has been locked. Please contact your administrator.");
                    }

                    return AuthenticationFailed(result, model.EmailAddress, "The provided credentials are incorrect.");
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Failed to login. Please contact the administrator.";
                _logging.Fatal($"Authentication Failed => Email: {model.EmailAddress}, Error: {ex}");
            }

            return Json(result);
        }

        private IActionResult AuthenticationFailed(Result result, string email, string message)
        {
            result.Success = false;
            result.Message = message;
            _logging.Error($"Authentication Failed => Email: {email}, Error: {message}");
            return Json(result);
        }

        private string GenerateJwtToken(UserAuthDTO user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, _JwtConfiguration.JwtSubject),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(DateTime.UtcNow).ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64),
                new Claim("UserId", user.UserId.ToString()),
                new Claim("UserType", user.UserType.ToString()),
                new Claim("FirstName", user.FirstName),
                new Claim("LastName", user.LastName),
                new Claim("EmailAddress", user.EmailAddress)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_JwtConfiguration.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _JwtConfiguration.JwtIssuer,
                audience: _JwtConfiguration.JwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("logoutUser")]
        public IActionResult LogoutUser([FromBody] UserRequestDTO model)
        {
            Result result = new Result(true);
            try
            {
                _logging.Fatal($"Logout user");
                _authenticationService.LogoutUser(model.UserId);
                result.Message = "User logout successfully";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }

            return Json(result);
        }




    }
}
