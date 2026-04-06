using AutoMapper;
using DTO.DTOs.Role;
using Entities.Role;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.Role
{
    public class RoleRightPermissionsDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_role_right_permissions, RoleRightPermissionDTO>()
            .ForMember(dest => dest.RoleAccessRightId, opt => opt.MapFrom(src => src.Role_access_right_id))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role_id))
            .ForMember(dest => dest.RightId, opt => opt.MapFrom(src => src.Right_id))
            .ForMember(dest => dest.RightLabel, opt => opt.MapFrom(src => src.Right_label))
            .ForMember(dest => dest.RightName, opt => opt.MapFrom(src => src.Right_name))
            .ForMember(dest => dest.SortOrder, opt => opt.MapFrom(src => src.Sort_order))
            .ForMember(dest => dest.PermissionCode, opt => opt.MapFrom(src => src.Permission_code))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ReverseMap();
        }
    }
}
