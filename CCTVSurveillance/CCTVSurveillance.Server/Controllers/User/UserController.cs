using Common.Helper;
using DTO.DTOs.Request;
using DTO.DTOs.User;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.User;

namespace CCTVSurveillance.Server.Controllers.Staff
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogging _logging;
        IConfiguration _configuration;
        public UserController(IUserService userService, 
            ILogging logging,
            IConfiguration configuration)
        {
            _userService = userService;
            _logging = logging;
            _configuration = configuration;
        }

        [HttpPost("updateUserStatus")]
        public IActionResult UpdateUserStatus([FromBody] UpdateUserStatusRequest dTO)
        {
            Result result = new Result(true);
            try
            {
                bool isSuccess = _userService.UpdateUserStatus(dTO);
                result.Message = "User status updated successfully";
                _logging.Fatal($"User status Change to {dTO.IsActive} successfully.");
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }
        
        [HttpPost("updatePassword")]
        public IActionResult UpdatePassword([FromBody] UpdateUserPasswordRequest dTO)
        {
            Result result = new Result(true);
            try
            {
                bool isSuccess = _userService.UpdateUserPassword(dTO);
                result.Message = "Password updated successfully";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addUpdateUser")]
        public IActionResult AddUpdateUser([FromBody] UserDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.AddUpdateUpdate(obj);
                if(obj.UserId > 0)
                {
                    result.Message = "userRecordUpdatedSuccessfully";
                }
                else
                {
                    result.Message = "userCreatedCheckEmail";
                }
            }
            catch (Exception exc)
            {
                result.Success = false;
                if (exc.Message == "userAlreadyExists")
                    result.Message = "userAlreadyExists";
                else if (obj.UserId > 0)
                    result.Message = "failedToUpdateUser";
                else
                    result.Message = "failedToCreateUser";
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        

        [HttpGet("getAllUsers")]
        public IActionResult GetAllUsers()
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.GetAllUsers();
                result.Data = users;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getUserById")]
        public IActionResult GetUserById([FromBody] UserRequestDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.GetUserById(obj.UserId);
                result.Data = users;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getUsersGridRecord")]
        public IActionResult GetUsersGridRecord([FromBody] UserRequestDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.GetUsersGridRecord(obj.UserId);
                result.Data = users;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("deleteUser")]
        public IActionResult DeleteUser(DeleteUserRequest obj)
        {
            Result result = new Result(true);

            try
            {
                bool isDeleted = _userService.DeleteUser(obj);

                result.Data = isDeleted;
                result.Success = true;
                result.Message = "userDeletedSuccessfully";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message; 
                _logging.Fatal(exc.Message);
            }

            return new JsonResult(result);
        }


        [HttpGet("getActiveUsers")]
        public IActionResult GetActiveUsers()
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.LoadActiveUsers();
                result.Data = users;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getUserSessionLogs")]
        public IActionResult GetUserSessionLogs([FromBody] UserRequestDTO obj)
        {
            Result result = new Result(true);
            try
            {
                var users = _userService.LoadUsersSessionLogs(obj.UserId);
                result.Data = users;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("verifyResetToken")]
        public IActionResult VerifyResetToken([FromBody] TokenRequest model)
        {
            try
            {
                // Fetch the verification record
                var record = _userService.GetUserVerificationByToken(model.Token);

                // Perform other checks like expiry, if necessary
                if (record.IsUsed)
                    return BadRequest(new { success = false, message = "Token has already been used." });

                if (record.ExpiryDate < DateTime.UtcNow)
                    return BadRequest(new { success = false, message = "Token has expired." });

                return Ok(new { success = true });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("resetPasswordWithToken")]
        public IActionResult ResetPasswordWithToken([FromBody] ResetPasswordModel model)
        {
            var record = _userService.GetUserVerificationByToken(model.Token);
            if (record == null || record.IsUsed || record.ExpiryDate < DateTime.UtcNow)
                return BadRequest(new { success = false, message = "Invalid or expired token." });

            var user = _userService.GetUserById(record.UserId);
            if (user == null)
                return NotFound(new { success = false, message = "User not found." });

            user.Password = CryptoEngine.Encrypt(model.NewPassword);
            _userService.UpdateUser(user);

            record.IsUsed = true;
            _userService.MarkTokenUsed(record.Token);

            return Ok(new { success = true, message = "Password set successfully." });
        }
    }
}
