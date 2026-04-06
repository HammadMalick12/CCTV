using AutoMapper;
using DTO.DTOs.Settings;
using Entities.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.Settings
{
    public class BrandingConfigurationsDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_branding_configuration, BrandingConfigurationsDTO>()
            .ForMember(dest => dest.ConfigId, opt => opt.MapFrom(src => src.Config_id))
            .ForMember(dest => dest.AppName, opt => opt.MapFrom(src => src.Application_name))
            .ForMember(dest => dest.TagLine, opt => opt.MapFrom(src => src.Tag_line))
            .ForMember(dest => dest.BrandColor, opt => opt.MapFrom(src => src.Brand_color))
            .ForMember(dest => dest.LogoUrl, opt => opt.MapFrom(src => src.Logo_url))
            .ForMember(dest => dest.FaviconUrl, opt => opt.MapFrom(src => src.Favicon_url))
            .ForMember(dest => dest.FooterText, opt => opt.MapFrom(src => src.Footer_text))
            .ForMember(dest => dest.IsDefault, opt => opt.MapFrom(src => src.Is_default))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Is_active))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ReverseMap();
        }
    }
}
