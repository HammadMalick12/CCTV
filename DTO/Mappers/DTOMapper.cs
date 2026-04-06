using AutoMapper;
using DTO.Mappers.NotificationAlerts;
using DTO.Mappers.NotificationLog;
using DTO.Mappers.Role;
using DTO.Mappers.Settings;
using DTO.Mappers.User;

namespace DTO.Mappers
{
    public class DTOMapper
    {
        public static MapperConfiguration Configure()
        {
            var config = new MapperConfiguration(cfg =>
            {
                DDLDTOMapper.Mapping(cfg);
                UserDTOMapper.Mapping(cfg);
                UserEmailVerificationDTOMapper.Mapping(cfg);
                UserSessionLogDTOMapper.Mapping(cfg);
                EventsDTOMapper.Mapping(cfg);
                AlarmResultDTOMapper.Mapping(cfg);
                EventFacesDTOMapper.Mapping(cfg);
                CsEventsNotesDTOMapper.Mapping(cfg);
                CsNotificationLogDTOMapper.Mapping(cfg);
                UserActivityLogDTOMapper.Mapping(cfg);
                EmailConfigurationsDTOMapper.Mapping(cfg);
                SMSConfigurationsDTOMapper.Mapping(cfg);
                BrandingConfigurationsDTOMapper.Mapping(cfg);
                RolesDTOMapper.Mapping(cfg);
                RightsDTOMapper.Mapping(cfg);
                RoleRightPermissionsDTOMapper.Mapping(cfg);
            });
            return config;
        }
    }
}
