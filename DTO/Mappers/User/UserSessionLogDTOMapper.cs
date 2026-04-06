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
    public class UserSessionLogDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_user_session_log, UserSessionLogDTO>()
            .ForMember(dest => dest.UserSessionLogId, opt => opt.MapFrom(src => src.User_session_log_id))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User_id))
            .ForMember(dest => dest.SessionId, opt => opt.MapFrom(src => src.Session_id))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.Ip_address))
            .ForMember(dest => dest.LoginTime, opt => opt.MapFrom(src => src.Login_time))
            .ForMember(dest => dest.LogoutTime, opt => opt.MapFrom(src => src.Logout_time))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ReverseMap();
        }
    }
}
