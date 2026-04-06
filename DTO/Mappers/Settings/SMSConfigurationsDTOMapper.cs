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
    public class SMSConfigurationsDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_sms_configurations, SMSConfigurationsDTO>()
            .ForMember(dest => dest.ConfigId, opt => opt.MapFrom(src => src.Config_id))
            .ForMember(dest => dest.AccountSid, opt => opt.MapFrom(src => src.Account_sid))
            .ForMember(dest => dest.AccountPassword, opt => opt.MapFrom(src => src.Account_password))
            .ForMember(dest => dest.FromNo, opt => opt.MapFrom(src => src.From_no))
            .ForMember(dest => dest.CountryCode, opt => opt.MapFrom(src => src.Country_code))
            .ForMember(dest => dest.IPAddress, opt => opt.MapFrom(src => src.Ip_address))
            .ForMember(dest => dest.Port, opt => opt.MapFrom(src => src.Port))
            .ForMember(dest => dest.SendSmsEnable, opt => opt.MapFrom(src => src.Send_sms_enable))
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
