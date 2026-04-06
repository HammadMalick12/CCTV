using DTO.DTOs.Role;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Role
{
    public interface IRoleService
    {
        List<RightDTO> GetAllRights();
        List<RoleDTO> GetAllRoles();
        RoleDTO GetRoleById(long roleId);
        long CreateRole(RoleDTO dto);
        RoleDTO UpdateRole(RoleDTO dto);
        (bool Success, string Message) DeleteRole(RoleDTO dto);
    }
}
