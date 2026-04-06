using AutoMapper;
using DTO.DTOs.User;
using Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.User
{
    public class UserEmailVerificationDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_user_email_verification, UserEmailVerificationDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User_id))
            .ForMember(dest => dest.Token, opt => opt.MapFrom(src => src.Token))
            .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.Expiry_date))
            .ForMember(dest => dest.IsUsed, opt => opt.MapFrom(src => src.Is_used))
            .ReverseMap();
        }
    }
}
