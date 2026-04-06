using Common.Helper;
using DTO.DTOs.Role;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices.Role;
using Services.IServices.Settings;
using Services.Services.Role;
using Services.Services.Settings;

namespace CCTVSurveillance.Server.Controllers.Role
{
    [Route("api/role")]
    [ApiController]
    [Authorize]
    public class RoleController : ControllerBase
    {
        public IConfiguration _configuration;
        private readonly ILogging _logging;
        private readonly IRoleService _roleService;
        public RoleController(IConfiguration configuration,
            ILogging logging,
            IRoleService RoleService)
        {
            _configuration = configuration;
            _logging = logging;
            _roleService = RoleService;
        }
        
        [HttpGet("loadAllRights")]
        public IActionResult LoadAllRights()
        {
            Result result = new Result(true);
            try
            {
                var data = _roleService.GetAllRights();
                result.Data = data;
                result.Message = "Records fetched successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpGet("loadAllRoles")]
        public IActionResult GetRoles()
        {
            Result result = new Result(true);
            try
            {
                var data =  _roleService.GetAllRoles();
                result.Data = data;
                result.Message = "Records fetched successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("getRoleById")]
        public IActionResult GetRole([FromBody] RoleDTO dto)
        {
            Result result = new Result(true);
            try
            {
                var data =  _roleService.GetRoleById(dto.RoleId);
                result.Data = data;
                result.Message = "Record fetched successfully.";
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

        [HttpPost("addUpdateRole")]
        public IActionResult AddUpdateRole(RoleDTO dto)
        {
            Result result = new Result(true);
            try
            {
                object response;

                if (dto.RoleId > 0)
                {
                    response = _roleService.UpdateRole(dto);
                    result.Message = "Record updated successfully.";
                }
                else
                {
                    response = _roleService.CreateRole(dto);
                    result.Message = "Record added successfully.";
                }

                result.Data = response;
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
                _logging.Fatal(exc.Message);
            }

            return new JsonResult(result);
        }

        [HttpPost("deleteRole")]
        public IActionResult DeleteRole(RoleDTO dto)
        {
            var result = new Result(true);
            try
            {
                var (success, message) = _roleService.DeleteRole(dto);

                result.Success = success;
                result.Message = message; 
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = "unexpectedError";
                _logging.Fatal(exc.Message);
            }
            return new JsonResult(result);
        }

    }
}
