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
    public class RolesDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_roles, RoleDTO>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role_id))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role_name))
            .ForMember(dest => dest.RoleDescription, opt => opt.MapFrom(src => src.Role_description))
            .ForMember(dest => dest.LandingPage, opt => opt.MapFrom(src => src.Landing_page))
            .ForMember(dest => dest.LandingPagePath, opt => opt.MapFrom(src => src.Landing_page_path))
            .ForMember(dest => dest.RoleCode, opt => opt.MapFrom(src => src.Role_code))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ReverseMap();
        }
    }
}
