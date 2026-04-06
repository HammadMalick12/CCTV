using DAO;
using Entities.Core;
using Entities.Events;
using Entities.NotificationAlerts;
using Entities.NotificationLog;
using Entities.Role;
using Entities.Settings;
using Entities.User;
using Microsoft.Extensions.DependencyInjection;
using ORM.MSSql;

namespace DependencyResolution.Modules
{
    internal static class RepositoryModule
    {
        public static void Configure(IServiceCollection services)
        {

            services.AddScoped<IRepository<List_item>, Repository<List_item>>();
            services.AddScoped<IDataContext<List_item>, DataContext<List_item>>();

            services.AddScoped<IRepository<Cs_User>, Repository<Cs_User>>();
            services.AddScoped<IDataContext<Cs_User>, DataContext<Cs_User>>();

            services.AddScoped<IRepository<Cs_user_email_verification>, Repository<Cs_user_email_verification>>();
            services.AddScoped<IDataContext<Cs_user_email_verification>, DataContext<Cs_user_email_verification>>();

            services.AddScoped<IRepository<Cs_user_session_log>, Repository<Cs_user_session_log>>();
            services.AddScoped<IDataContext<Cs_user_session_log>, DataContext<Cs_user_session_log>>();

            services.AddScoped<IRepository<Cs_Events>, Repository<Cs_Events>>();
            services.AddScoped<IDataContext<Cs_Events>, DataContext<Cs_Events>>();

            services.AddScoped<IRepository<Cs_alarm_result>, Repository<Cs_alarm_result>>();
            services.AddScoped<IDataContext<Cs_alarm_result>, DataContext<Cs_alarm_result>>();

            services.AddScoped<IRepository<Cs_event_faces>, Repository<Cs_event_faces>>();
            services.AddScoped<IDataContext<Cs_event_faces>, DataContext<Cs_event_faces>>();

            services.AddScoped<IRepository<Cs_events_notes>, Repository<Cs_events_notes>>();
            services.AddScoped<IDataContext<Cs_events_notes>, DataContext<Cs_events_notes>>();

            services.AddScoped<IRepository<Cs_notification_log>, Repository<Cs_notification_log>>();
            services.AddScoped<IDataContext<Cs_notification_log>, DataContext<Cs_notification_log>>();

            services.AddScoped<IRepository<Cs_user_activity_log>, Repository<Cs_user_activity_log>>();
            services.AddScoped<IDataContext<Cs_user_activity_log>, DataContext<Cs_user_activity_log>>();

            services.AddScoped<IRepository<cs_email_configurations>, Repository<cs_email_configurations>>();
            services.AddScoped<IDataContext<cs_email_configurations>, DataContext<cs_email_configurations>>();

            services.AddScoped<IRepository<Cs_sms_configurations>, Repository<Cs_sms_configurations>>();
            services.AddScoped<IDataContext<Cs_sms_configurations>, DataContext<Cs_sms_configurations>>();

            services.AddScoped<IRepository<Cs_branding_configuration>, Repository<Cs_branding_configuration>>();
            services.AddScoped<IDataContext<Cs_branding_configuration>, DataContext<Cs_branding_configuration>>();

            services.AddScoped<IRepository<Cs_roles>, Repository<Cs_roles>>();
            services.AddScoped<IDataContext<Cs_roles>, DataContext<Cs_roles>>();

            services.AddScoped<IRepository<Cs_rights>, Repository<Cs_rights>>();
            services.AddScoped<IDataContext<Cs_rights>, DataContext<Cs_rights>>();

            services.AddScoped<IRepository<Cs_role_right_permissions>, Repository<Cs_role_right_permissions>>();
            services.AddScoped<IDataContext<Cs_role_right_permissions>, DataContext<Cs_role_right_permissions>>();
        }
    }
}
