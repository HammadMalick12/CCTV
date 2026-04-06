using Microsoft.Extensions.DependencyInjection;
using Services.IServices;
using Services.IServices.Dashboard;
using Services.IServices.Email;
using Services.IServices.Events;
using Services.IServices.ISmsService;
using Services.IServices.LiveSteam;
using Services.IServices.Role;
using Services.IServices.Settings;
using Services.IServices.User;
using Services.Services;
using Services.Services.Dashboard;
using Services.Services.Email;
using Services.Services.Events;
using Services.Services.LiveSteam;
using Services.Services.Role;
using Services.Services.Settings;
using Services.Services.SmsService;
using Services.Services.User;
using System.Net;

namespace DependencyResolution.Modules
{
    internal static class ServiceModule
    {
        public static void Configure(IServiceCollection services)
        {
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IDDLService, DDLService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IEventsService, EventsService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISmsService, SmsService>();
            services.AddScoped<IFFmpegService, FFmpegService>();
            services.AddScoped<IUserActivityLog, UserActivityLogService>();
            services.AddScoped<IEmailConfigService, EmailConfigService>();
            services.AddScoped<ISMSConfigService, SMSConfigService>();
            services.AddScoped<IBrandingConfigService, BrandingConfigService>();
            services.AddScoped<IRoleService, RoleService>();

        }
    }
}
