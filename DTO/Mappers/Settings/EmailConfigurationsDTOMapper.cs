using AutoMapper;
using DTO.DTOs.Settings;
using DTO.DTOs.User;
using Entities.Settings;
using Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.Settings
{
    public class EmailConfigurationsDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<cs_email_configurations, EmailConfigurationsDTO>()
            .ForMember(dest => dest.ConfigId, opt => opt.MapFrom(src => src.Config_id))
            .ForMember(dest => dest.EmailFrom, opt => opt.MapFrom(src => src.Email_from))
            .ForMember(dest => dest.SmtpHost, opt => opt.MapFrom(src => src.Smtp_host))
            .ForMember(dest => dest.SmtpPort, opt => opt.MapFrom(src => src.Smtp_port))
            .ForMember(dest => dest.SmtpUser, opt => opt.MapFrom(src => src.Smtp_user))
            .ForMember(dest => dest.SmtpPass, opt => opt.MapFrom(src => src.Smtp_pass))
            .ForMember(dest => dest.SendEmailEnable, opt => opt.MapFrom(src => src.Send_email_enable))
            .ForMember(dest => dest.AdminEmail, opt => opt.MapFrom(src => src.Admin_email))
            .ForMember(dest => dest.ConfigEmail, opt => opt.MapFrom(src => src.Config_email))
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
