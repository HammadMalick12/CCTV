using Common.Helper;
using DTO.DTOs.Request;
using Logging;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.User;

namespace CCTVSurveillance.Server.Controllers.User
{
    [Route("api/user-verification")]
    [ApiController]
    public class UserVerificationController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogging _logging;
        IConfiguration _configuration;

        public UserVerificationController(IUserService userService,
            ILogging logging,
            IConfiguration configuration)
        {
            _userService = userService;
            _logging = logging;
            _configuration = configuration;
        }

        [HttpPost("verifyResetToken")]
        public IActionResult VerifyResetToken([FromBody] TokenRequest model)
        {
            var result = new Result(true);
            try
            {
                // Fetch the verification record
                var record = _userService.GetUserVerificationByToken(model.Token);

                if (record == null)
                {
                    result.Success = false;
                    result.Message = "Token is invalid.";
                    return new JsonResult(result);
                }

                if (record.IsUsed)
                {
                    result.Success = false;
                    result.Message = "Token has already been used.";
                    return new JsonResult(result);
                }

                if (record.ExpiryDate < DateTime.UtcNow)
                {
                    result.Success = false;
                    result.Message = "Token has expired.";
                    return new JsonResult(result);
                }

                result.Data = record;
                result.Message = "Token is valid.";
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                // You can also log this
                result.Success = false;
                result.Message = "An error occurred while verifying the token.";
                return new JsonResult(result);
            }
        }



        [HttpPost("resetPasswordWithToken")]
        public IActionResult ResetPasswordWithToken([FromBody] ResetPasswordModel model)
        {
            var result = new Result(true);

            try
            {
                // Validate token
                var record = _userService.GetUserVerificationByToken(model.Token);
                if (record == null)
                {
                    result.Success = false;
                    result.Message = "Invalid token.";
                    return new JsonResult(result);
                }

                if (record.IsUsed)
                {
                    result.Success = false;
                    result.Message = "Token has already been used.";
                    return new JsonResult(result);
                }

                if (record.ExpiryDate < DateTime.UtcNow)
                {
                    result.Success = false;
                    result.Message = "Token has expired.";
                    return new JsonResult(result);
                }

                // Fetch user
                var user = _userService.GetUserById(record.UserId);
                if (user == null)
                {
                    result.Success = false;
                    result.Message = "User not found.";
                    return new JsonResult(result);
                }

                // Update password
                user.Password = CryptoEngine.Encrypt(model.NewPassword);
                user.IsEmailConfirmed = true;

                _userService.UpdateUser(user);

                // Mark token as used
                record.IsUsed = true;
                _userService.MarkTokenUsed(record.Token);

                result.Message = "Password has been reset successfully.";
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "An error occurred while resetting password.";
                result.Data = ex.Message; // Optional: only expose this in dev mode
                return new JsonResult(result);
            }
        }

    }
}
