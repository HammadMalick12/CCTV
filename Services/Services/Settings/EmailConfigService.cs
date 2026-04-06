using AutoMapper;
using Common.Helper;
using Common;
using DAO;
using DAO.User;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.IServices.Email;
using Services.IServices.ISmsService;
using Services.IServices.User;
using Services.IServices.Settings;
using Entities.Settings;
using DTO.DTOs.Settings;
using DAO.Settings;

namespace Services.Services.Settings
{
    public class EmailConfigService : IEmailConfigService
    {
        private readonly IRepository<cs_email_configurations> _emailConfigurationRepository;
        private readonly IUserActivityLog _activityLogService;
        private readonly IRepository<Cs_user_session_log> _userSessionLogRepository;
        private readonly IRepository<Cs_User> _UserRepository;
        IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogging _logging;

        public EmailConfigService(IRepository<cs_email_configurations> EmailConfigurationRepository,
            IUserActivityLog activityLogService,
            IRepository<Cs_User> UserRepository,
            IRepository<Cs_user_session_log> userSessionLogRepository,
            IConfiguration configuration,
            IMapper mapper,
            ILogging logger
            )
        {
            _emailConfigurationRepository = EmailConfigurationRepository;
            _activityLogService = activityLogService;
            _UserRepository = UserRepository;
            _userSessionLogRepository = userSessionLogRepository;
            _configuration = configuration;
            _mapper = mapper;
            _logging = logger;
        }
        public EmailConfigurationsDTO AddUpdateEmailConfiguration(EmailConfigurationsDTO obj)
        {
            long actorId = 0;

            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                actorId = long.Parse(obj.EncUserID);
            }

            // Map DTO to Entity
            var entity = _mapper.Map<EmailConfigurationsDTO, cs_email_configurations>(obj);

            // === Handle default flag ===
            if (obj.IsDefault == true)
            {
                var allConfigs = _emailConfigurationRepository
                    .GetList(Database.MAIN, EmailConfigurationsDAO.GetAllEmailConfigurations)
                    .Where(x => x.Is_default == true && x.Config_id != obj.ConfigId && x.Is_deleted != true)
                    .ToList();

                foreach (var config in allConfigs)
                {
                    config.Is_default = false;
                    _emailConfigurationRepository.Update(config);
                }
            }

            if (obj.ConfigId > 0)
            {
                // === Update ===
                entity.Updated_by = actorId;
                entity.Update_date = DateTime.Now;

                _emailConfigurationRepository.Update(entity);

                // === Add activity log ===
                var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

                string actorUserInfo = actorUser != null
                    ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                    : $"User ID {actorId}";

                string details = $"Email configuration (ID: {obj.ConfigId}) updated by {actorUserInfo}.";

                AddActivityLog("UpdateEmailConfiguration", "Email Configuration", details, obj.EncUserID);
            }
            else
            {
                // === Insert ===
                entity.Created_by = actorId;
                entity.Create_date = DateTime.Now;
                entity.Is_deleted = false;

                long configId = _emailConfigurationRepository.Insert(entity);

                string details = $"Email configuration (ID: {configId}) created by User ID {actorId}.";
                AddActivityLog("CreateEmailConfiguration", "Email Configuration", details, obj.EncUserID);
            }

            return obj;
        }



        public bool DeleteEmailConfigurationById(EmailConfigurationsDTO obj)
        {
            long actorId = 0;

            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                actorId = long.Parse(obj.EncUserID);
            }

            // Get actor (who is deleting)
            var actorUser = _UserRepository
                .GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId })
                .FirstOrDefault();

            string actorUserInfo = actorUser != null
                ? $"{actorUser.First_name} {actorUser.Last_name}, (ID: {actorUser.User_id})"
                : $"User ID {actorId}";

            // Get the email config being deleted
            var emailConfig = _emailConfigurationRepository
                .GetList(Database.MAIN, EmailConfigurationsDAO.GetEmailConfigurationById, new { ConfigId = obj.ConfigId })
                .FirstOrDefault();

            if (emailConfig == null)
                return false;

            string deletedConfigInfo = $"SMTP: {emailConfig.Smtp_host}, From: {emailConfig.Email_from}, Config ID: {emailConfig.Config_id}";

            string details = $"Email configuration '{deletedConfigInfo}' was deleted by '{actorUserInfo}'.";

            string deleteQuery = string.Format(
                EmailConfigurationsDAO.DeleteEmailConfigurationQuery,
                obj.ConfigId,
                actorId
            );
            _emailConfigurationRepository.ExecuteQuery(deleteQuery);

            // Log
            AddActivityLog("DeleteEmailConfiguration", "Email Configuration", details, obj.EncUserID);
            _logging.Info($"Email configuration ID '{obj.ConfigId}' was deleted by '{actorUserInfo}'");

            return true;
        }


        public EmailConfigurationsDTO GetDefaultEmailConfiguration()
        {
            var config = _emailConfigurationRepository
                .GetList(Database.MAIN, EmailConfigurationsDAO.GetDefaultEmailConfiguration)
                .FirstOrDefault();

            if (config == null)
                return null;

            return _mapper.Map<cs_email_configurations, EmailConfigurationsDTO>(config);
        }

        public EmailConfigurationsDTO LoadEmailConfigurationById(long id)
        {
            var config = _emailConfigurationRepository
                .GetList(Database.MAIN, EmailConfigurationsDAO.GetEmailConfigurationById, new { ConfigId = id })
                .FirstOrDefault();

            return config != null
                ? _mapper.Map<cs_email_configurations, EmailConfigurationsDTO>(config)
                : null;
        }

        public IEnumerable<EmailConfigurationsDTO> LoadEmailConfigurationGrid()
        {
            var configs = _emailConfigurationRepository
                .GetList(Database.MAIN, EmailConfigurationsDAO.GetAllEmailConfigurations).ToList();

            return configs.Select(config =>
                _mapper.Map<cs_email_configurations, EmailConfigurationsDTO>(config)
            );
        }

        private void AddActivityLog(string Activity, string Area, string Details, string userId)
        {
            UserActivityLogDTO objLog = new UserActivityLogDTO();
            objLog.Activity = Activity;
            objLog.Area = Area;
            objLog.Details = Details;
            objLog.EncUserID = userId;
            if (!string.IsNullOrEmpty(userId))
                _activityLogService.Add(objLog);
        }
    }
}
