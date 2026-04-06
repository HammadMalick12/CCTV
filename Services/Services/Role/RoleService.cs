using AutoMapper;
using Common;
using DAO;
using DAO.Role;
using DAO.User;
using DTO.DTOs.Role;
using Entities.Role;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using Services.IServices.Role;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Services.Services.Role
{
    public class RoleService : IRoleService
    {
        private readonly IRepository<Cs_roles> _RoleRepository;
        private readonly IRepository<Cs_rights> _RightsRepository;
        private readonly IRepository<Cs_role_right_permissions> _RightPermissionRepository;
        private readonly IRepository<Cs_User> _UserRepository;
        private readonly IMapper _mapper;
        private readonly ILogging _logging;

        public RoleService(
            IRepository<Cs_roles> RoleRepository,
            IRepository<Cs_rights> RightsRepository,
            IRepository<Cs_role_right_permissions> RightPermissionRepository,
            IRepository<Cs_User> UserRepository,
            IMapper mapper,
            ILogging logging)
        {
            _RoleRepository = RoleRepository;
            _RightsRepository = RightsRepository;
            _RightPermissionRepository = RightPermissionRepository;
            _UserRepository = UserRepository;
            _mapper = mapper;
            _logging = logging;
        }

        /// <summary>
        /// Retrieves all roles with their permissions.
        /// </summary>
        public List<RightDTO> GetAllRights()
        {
            var rights = _RightsRepository.GetList(Database.MAIN, RightsDAO.GetAllRightsQuery).ToList();

            return _mapper.Map<List<Cs_rights>, List<RightDTO>>(rights);
        }

        /// <summary>
        /// Retrieves all roles with their permissions.
        /// </summary>
        public List<RoleDTO> GetAllRoles()
        {
            var roles = _RoleRepository.GetList(Database.MAIN, RolesDAO.GetAllRolesQuery);
            var roleDtos = new List<RoleDTO>();

            foreach (var role in roles)
            {
                var permissions = _RightPermissionRepository
                    .GetList(Database.MAIN, RoleRightsPermissionsDAO.GetRoleRightPermissionsQuery, new { RoleId = role.Role_id }).ToList();

                roleDtos.Add(new RoleDTO
                {
                    RoleId = role.Role_id,
                    RoleName = role.Role_name,
                    RoleDescription = role.Role_description,
                    LandingPage = role.Landing_page,
                    LandingPagePath = role.Landing_page_path,
                    RoleRights = permissions.Select(p => new RoleRightPermissionDTO
                    {
                        RightId = p.Right_id ?? 0,
                        RightLabel = p.Right_label ?? "",
                        PermissionCode = p.Permission_code ?? 0
                    }).ToList()
                });
            }

            return roleDtos;
        }

        /// <summary>
        /// Creates a new role and assigns permissions.
        /// </summary>
        public long CreateRole(RoleDTO dto)
        {
            if (string.IsNullOrEmpty(dto.EncUserID))
                throw new ArgumentException("EncUserID cannot be null or empty");

            long actorId = long.Parse(dto.EncUserID);
            dto.CreatedBy = actorId;
            dto.IsDeleted = false;

            var dbEntity = _mapper.Map<RoleDTO, Cs_roles>(dto);
            long newRoleId = _RoleRepository.Insert(dbEntity);

            if (dto.RoleRights != null && dto.RoleRights.Any())
            {
                foreach (var right in dto.RoleRights)
                {
                    right.RoleId = newRoleId;
                    right.CreatedBy = actorId;
                    right.IsDeleted = false;

                    var dbRolePermission = _mapper.Map<RoleRightPermissionDTO, Cs_role_right_permissions>(right);
                    _RightPermissionRepository.Insert(dbRolePermission);
                }
            }

            return newRoleId;
        }

        /// <summary>
        /// Soft deletes a role and its related permissions if it is not assigned to any user.
        /// </summary>
        public (bool Success, string Message) DeleteRole(RoleDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.EncUserID))
                return (false, "invalidUser");

            var role = _RoleRepository.GetList(Database.MAIN, RolesDAO.GetRoleById, new { RoleId = dto.RoleId })
                                      .FirstOrDefault();

            if (role == null)
                return (false, "roleNotFound");

            var assignedUsers = _UserRepository.GetList(
                Database.MAIN,
                UserDAO.GetUserByRoleIdQuery,
                new { RoleId = dto.RoleId }
            );

            if (assignedUsers.Any())
                return (false, "roleAssignedToUserCannotBeDeleted");

            long actorId = long.Parse(dto.EncUserID);
            role.Is_deleted = true;
            role.Updated_by = actorId;
            _RoleRepository.Update(role);

            var roleRights = _RightPermissionRepository
                .GetList(Database.MAIN, RoleRightsPermissionsDAO.GetRoleRightPermissionsByIdQuery, new { RoleId = dto.RoleId })
                .ToList();

            foreach (var right in roleRights)
            {
                right.Is_deleted = true;
                right.Updated_by = actorId;
                _RightPermissionRepository.Update(right);
            }

            return (true, "roleDeletedSuccessfully");
        }



        /// <summary>
        /// Gets role details and permissions by role ID.
        /// </summary>
        public RoleDTO GetRoleById(long roleId)
        {
            var role = _RoleRepository.GetList(Database.MAIN, RolesDAO.GetRoleById, new { RoleId = roleId })
                .FirstOrDefault();

            if (role == null || role.Is_deleted == true)
                return null;

            var roleDto = _mapper.Map<Cs_roles, RoleDTO>(role);

            var rolePermissions = _RightPermissionRepository
                .GetList(Database.MAIN, RoleRightsPermissionsDAO.GetRoleRightPermissionsByRoleIdQuery, new { RoleId = roleId })
                .Where(p => p.Is_deleted == false || p.Is_deleted == null)
                .ToList();

            roleDto.RoleRights = _mapper.Map<List<Cs_role_right_permissions>, List<RoleRightPermissionDTO>>(rolePermissions);

            return roleDto;
        }

        /// <summary>
        /// Updates an existing role and its permissions.
        /// </summary>
        public RoleDTO UpdateRole(RoleDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Role data is required.");

            if (string.IsNullOrEmpty(dto.EncUserID))
                throw new ArgumentException("EncUserID cannot be null or empty");

            if (!long.TryParse(dto.EncUserID, out long actorId))
                throw new ArgumentException("Invalid EncUserID.");

            var existingRole = _RoleRepository.GetList(Database.MAIN, RolesDAO.GetRoleById, new { RoleId = dto.RoleId })
                .FirstOrDefault();

            if (existingRole == null || existingRole.Is_deleted == true)
                throw new Exception("Role not found.");

            existingRole.Role_name = dto.RoleName;
            existingRole.Role_description = dto.RoleDescription;
            existingRole.Landing_page = dto.LandingPage;
            existingRole.Updated_by = actorId;
            existingRole.Update_date = DateTime.UtcNow;

            _RoleRepository.Update(existingRole);

            _RightPermissionRepository.ExecuteQuery(RolesDAO.DeleteRolePermissionsByRoleId, new
            {
                RoleId = dto.RoleId,
                UpdatedBy = actorId,
                UpdateDate = DateTime.UtcNow
            });

            if (dto.RoleRights != null && dto.RoleRights.Any())
            {
                foreach (var permission in dto.RoleRights)
                {
                    var entity = new Cs_role_right_permissions
                    {
                        Role_id = dto.RoleId,
                        Right_id = permission.RightId,
                        Permission_code = permission.PermissionCode,
                        Is_deleted = false,
                        Created_by = actorId,
                        Create_date = DateTime.UtcNow
                    };

                    _RightPermissionRepository.Insert(entity);
                }
            }

            return dto;
        }
    }
}
