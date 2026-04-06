using AutoMapper;
using DTO.DTOs;
using DTO.DTOs.User;
using Entities.Core;
using Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.User
{
    public class UserDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {

            cfg.CreateMap<Cs_User, UserAuthDTO>()
               .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User_id))
               .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.First_name))
               .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Last_name))
               .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email_address))
               .ForMember(dest => dest.UserType, opt => opt.MapFrom(src => src.User_type))
               .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
               .ForMember(dest => dest.LastLoginTime, opt => opt.MapFrom(src => src.Last_login_time))
               .ForMember(dest => dest.UserPhotoPath, opt => opt.MapFrom(src => src.User_photo_path))
               .ReverseMap();

            cfg.CreateMap<Cs_User, UserDTO>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User_id))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.First_name))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Last_name))
            .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email_address))
            .ForMember(dest => dest.Cnic, opt => opt.MapFrom(src => src.Cnic))
            .ForMember(dest => dest.ServiceNumber, opt => opt.MapFrom(src => src.Service_number))
            .ForMember(dest => dest.UserType, opt => opt.MapFrom(src => src.User_type))
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role_id))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role_name))
            .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
            .ForMember(dest => dest.LastLoginTime, opt => opt.MapFrom(src => src.Last_login_time))
            .ForMember(dest => dest.UserPhotoPath, opt => opt.MapFrom(src => src.User_photo_path))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Is_active))
            .ForMember(dest => dest.IsEmailConfirmed, opt => opt.MapFrom(src => src.Is_email_confirmed))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.status))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.IsNotificationEnable, opt => opt.MapFrom(src => src.Is_notification_enable))
            .ForMember(dest => dest.LoginTime, opt => opt.MapFrom(src => src.Login_time))
            .ForMember(dest => dest.LogoutTime, opt => opt.MapFrom(src => src.Logout_time))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.Ip_address))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ReverseMap();
        }
    }
}
