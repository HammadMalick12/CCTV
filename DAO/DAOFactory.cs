using DAO.Core;
using DAO.NotificationAlerts;
using DAO.NotificationLog;
using DAO.Role;
using DAO.Settings;
using DAO.User;
using DTO.DTOs.User;
using Entities.Base;
using Entities.Core;
using Entities.Events;
using Entities.NotificationAlerts;
using Entities.NotificationLog;
using Entities.Role;
using Entities.Settings;
using Entities.User;

namespace DAO
{
    public class DAOFactory<T> where T : BaseEntity, new()
    {
        public static readonly Dictionary<Type, Type> ModelMap = new Dictionary<Type, Type>();

        static DAOFactory()
        {
            ModelMap.Add(typeof(List_item), typeof(DDLlistDAO));
            ModelMap.Add(typeof(Cs_User), typeof(UserDAO));
            ModelMap.Add(typeof(Cs_user_email_verification), typeof(UserEmailVerificationDAO));
            ModelMap.Add(typeof(Cs_user_session_log), typeof(UserSessionLogDAO));
            ModelMap.Add(typeof(Cs_Events), typeof(EventsDAO));
            ModelMap.Add(typeof(Cs_alarm_result), typeof(AlarmResultDAO));
            ModelMap.Add(typeof(Cs_event_faces), typeof(EventFacesDAO));
            ModelMap.Add(typeof(Cs_events_notes), typeof(CsEventsNotesDAO));
            ModelMap.Add(typeof(Cs_notification_log ), typeof(CsNotificationLogDAO));
            ModelMap.Add(typeof(Cs_user_activity_log ), typeof(UserActivityLogDAO));
            ModelMap.Add(typeof(cs_email_configurations ), typeof(EmailConfigurationsDAO));
            ModelMap.Add(typeof(Cs_sms_configurations ), typeof(SMSConfigurationsDAO));
            ModelMap.Add(typeof(Cs_branding_configuration ), typeof(BrandConfigurationsDAO));
            ModelMap.Add(typeof(Cs_roles ), typeof(RolesDAO));
            ModelMap.Add(typeof(Cs_rights ), typeof(RightsDAO));
            ModelMap.Add(typeof(Cs_role_right_permissions ), typeof(RoleRightsPermissionsDAO));
        }

        internal static IDAO GetDAO()
        {
            IDAO obj;
            if (ModelMap.ContainsKey(typeof(T)))
            {
                obj = (IDAO)Activator.CreateInstance(ModelMap[typeof(T)]);
            }
            else
            {
                throw new NotImplementedException(string.Format("DAO Object is not implemented for model type '{0}' ", typeof(T).Name));
            }

            return obj;
        }
    }
}
