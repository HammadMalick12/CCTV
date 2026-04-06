using AutoMapper;
using Common;
using DAO;
using DAO.Settings;
using DAO.User;
using DTO.DTOs.Settings;
using DTO.DTOs.User;
using Entities.Settings;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using Services.IServices.Settings;
using Services.IServices.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Settings
{
    public class SMSConfigService : ISMSConfigService
    {

        private readonly IRepository<Cs_sms_configurations> _smsConfigurationRepository;
        private readonly IUserActivityLog _activityLogService;
        private readonly IRepository<Cs_user_session_log> _userSessionLogRepository;
        private readonly IRepository<Cs_User> _UserRepository;
        IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogging _logging;

        public SMSConfigService(IRepository<Cs_sms_configurations> SMSConfigurationRepository,
            IUserActivityLog activityLogService,
            IRepository<Cs_User> UserRepository,
            IRepository<Cs_user_session_log> userSessionLogRepository,
            IConfiguration configuration,
            IMapper mapper,
            ILogging logger
            )
        {
            _smsConfigurationRepository = SMSConfigurationRepository;
            _activityLogService = activityLogService;
            _UserRepository = UserRepository;
            _userSessionLogRepository = userSessionLogRepository;
            _configuration = configuration;
            _mapper = mapper;
            _logging = logger;
        }
        public SMSConfigurationsDTO AddUpdateSMSConfiguration(SMSConfigurationsDTO obj)
        {
            long actorId = 0;

            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                actorId = long.Parse(obj.EncUserID);
            }

            // Map DTO to Entity
            var entity = _mapper.Map<SMSConfigurationsDTO, Cs_sms_configurations>(obj);

            // === Handle default flag ===
            if (obj.IsDefault == true)
            {
                var allConfigs = _smsConfigurationRepository
                    .GetList(Database.MAIN, SMSConfigurationsDAO.GetAllSMSConfigurations)
                    .Where(x => x.Is_default == true && x.Config_id != obj.ConfigId && x.Is_deleted != true)
                    .ToList();

                foreach (var config in allConfigs)
                {
                    config.Is_default = false;
                    _smsConfigurationRepository.Update(config);
                }
            }

            if (obj.ConfigId > 0)
            {
                // === Update ===
                entity.Updated_by = actorId;
                entity.Update_date = DateTime.Now;

                _smsConfigurationRepository.Update(entity);

                // === Add activity log ===
                var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

                string actorUserInfo = actorUser != null
                    ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                    : $"User ID {actorId}";

                string details = $"SMS configuration (ID: {obj.ConfigId}) updated by {actorUserInfo}.";

                AddActivityLog("UpdateSMSConfiguration", "SMS Configuration", details, obj.EncUserID);
            }
            else
            {
                // === Insert ===
                entity.Created_by = actorId;
                entity.Create_date = DateTime.Now;
                entity.Is_deleted = false;

                long configId = _smsConfigurationRepository.Insert(entity);

                string details = $"SMS configuration (ID: {configId}) created by User ID {actorId}.";
                AddActivityLog("CreateSMSConfiguration", "SMS Configuration", details, obj.EncUserID);
            }

            return obj;
        }



        public bool DeleteSMSConfigurationById(SMSConfigurationsDTO obj)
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

            // Get the sms config being deleted
            var smsConfig = _smsConfigurationRepository
                .GetList(Database.MAIN, SMSConfigurationsDAO.GetSMSConfigurationById, new { ConfigId = obj.ConfigId })
                .FirstOrDefault();

            if (smsConfig == null)
                return false;

            string deletedConfigInfo = $"Account SID: {smsConfig.Account_sid}, From: {smsConfig.From_no}, Config ID: {smsConfig.Config_id}";

            string details = $"SMS configuration '{deletedConfigInfo}' was deleted by '{actorUserInfo}'.";

            string deleteQuery = string.Format(
                SMSConfigurationsDAO.DeleteSMSConfigurationQuery,
                obj.ConfigId,
                actorId
            );
            _smsConfigurationRepository.ExecuteQuery(deleteQuery);

            // Log
            AddActivityLog("DeleteSMSConfiguration", "SMS Configuration", details, obj.EncUserID);
            _logging.Info($"SMS configuration ID '{obj.ConfigId}' was deleted by '{actorUserInfo}'");

            return true;
        }


        public SMSConfigurationsDTO GetDefaultSMSConfiguration()
        {
            var config = _smsConfigurationRepository
                .GetList(Database.MAIN, SMSConfigurationsDAO.GetDefaultSMSConfiguration)
                .FirstOrDefault();

            if (config == null)
                return null;

            return _mapper.Map<Cs_sms_configurations, SMSConfigurationsDTO>(config);
        }

        public SMSConfigurationsDTO LoadSMSConfigurationById(long id)
        {
            var config = _smsConfigurationRepository
                .GetList(Database.MAIN, SMSConfigurationsDAO.GetSMSConfigurationById, new { ConfigId = id })
                .FirstOrDefault();

            return config != null
                ? _mapper.Map<Cs_sms_configurations, SMSConfigurationsDTO>(config)
                : null;
        }

        public IEnumerable<SMSConfigurationsDTO> LoadSMSConfigurationGrid()
        {
            var configs = _smsConfigurationRepository
                .GetList(Database.MAIN, SMSConfigurationsDAO.GetAllSMSConfigurations).ToList();

            return configs.Select(config =>
                _mapper.Map<Cs_sms_configurations, SMSConfigurationsDTO>(config)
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
