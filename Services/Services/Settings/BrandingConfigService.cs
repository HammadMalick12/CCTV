using AutoMapper;
using Common;
using DAO;
using DAO.Settings;
using DAO.User;
using DocumentFormat.OpenXml.EMMA;
using DTO.DTOs.Common;
using DTO.DTOs.Settings;
using DTO.DTOs.User;
using Entities.Settings;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Services.IServices.Settings;
using Services.IServices.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.Settings
{
    public class BrandingConfigService : IBrandingConfigService
    {
        private readonly IRepository<Cs_branding_configuration> _brandingConfigurationRepository;
        private readonly IUserActivityLog _activityLogService;
        private readonly IRepository<Cs_user_session_log> _userSessionLogRepository;
        private readonly IRepository<Cs_User> _UserRepository;
        IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogging _logging;
        private readonly WebSettings _webSettings;


        public BrandingConfigService(IRepository<Cs_branding_configuration> BrandingConfigurationRepository,
            IUserActivityLog activityLogService,
            IRepository<Cs_User> UserRepository,
            IRepository<Cs_user_session_log> userSessionLogRepository,
            IConfiguration configuration,
            IMapper mapper,
            ILogging logger,
           IOptions<WebSettings> webSettings
            )
        {
            _brandingConfigurationRepository = BrandingConfigurationRepository;
            _activityLogService = activityLogService;
            _UserRepository = UserRepository;
            _userSessionLogRepository = userSessionLogRepository;
            _configuration = configuration;
            _mapper = mapper;
            _logging = logger;
            _webSettings = webSettings.Value;
        }


        public async Task<BrandingConfigurationsDTO> AddUpdateBrandingConfiguration(BrandingConfigurationsDTO obj)
        {
            long actorId = 0;

            if (!string.IsNullOrEmpty(obj.EncUserID))
            {
                actorId = long.Parse(obj.EncUserID);
            }

            var entity = _mapper.Map<BrandingConfigurationsDTO, Cs_branding_configuration>(obj);

            // === Set other configs to not default if new one is default ===
            if (obj.IsDefault)
            {
                var allConfigs = _brandingConfigurationRepository
                    .GetList(Database.MAIN, BrandConfigurationsDAO.GetAllBrandingConfigurations)
                    .Where(x => x.Is_default == true && x.Config_id != obj.ConfigId && x.Is_deleted != true)
                    .ToList();

                foreach (var config in allConfigs)
                {
                    config.Is_default = false;
                    _brandingConfigurationRepository.Update(config);
                }
            }

            // === Handle Logo upload ===
            if (obj.Logo != null && obj.Logo.Length > 0)
            {
                var logoPath = Path.Combine("Documents", "uploads", "branding", Guid.NewGuid() + Path.GetExtension(obj.Logo.FileName));
                var fullLogoPath = Path.Combine(_webSettings.BasePath, logoPath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullLogoPath)!);
                using var stream = new FileStream(fullLogoPath, FileMode.Create);
                await obj.Logo.CopyToAsync(stream);
                entity.Logo_url = "/" + logoPath.Replace("\\", "/");
            }

            // === Handle Favicon upload ===
            if (obj.Favicon != null && obj.Favicon.Length > 0)
            {
                var favPath = Path.Combine("Documents", "uploads", "branding", Guid.NewGuid() + Path.GetExtension(obj.Favicon.FileName));
                var fullFavPath = Path.Combine(_webSettings.BasePath, favPath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullFavPath)!);
                using var stream = new FileStream(fullFavPath, FileMode.Create);
                await obj.Favicon.CopyToAsync(stream);
                entity.Favicon_url = "/" + favPath.Replace("\\", "/");
            }

            if (obj.ConfigId > 0)
            {
                // === Update ===
                entity.Updated_by = actorId;
                entity.Update_date = DateTime.Now;

                _brandingConfigurationRepository.Update(entity);
            }
            else
            {
                // === Insert ===
                entity.Created_by = actorId;
                entity.Create_date = DateTime.Now;
                entity.Is_deleted = false;

                long newConfigId = _brandingConfigurationRepository.Insert(entity);
                obj.ConfigId = newConfigId;
            }

            // === Log Activity ===
            var actorUser = _UserRepository.GetList(Database.MAIN, UserDAO.GetUserByIdQuery, new { UserId = actorId }).FirstOrDefault();

            string actorUserInfo = actorUser != null
                ? $"{actorUser.First_name} {actorUser.Last_name} (ID: {actorUser.User_id})"
                : $"User ID {actorId}";

            string action = obj.ConfigId > 0 ? "UpdateBrandingConfiguration" : "CreateBrandingConfiguration";
            string details = obj.ConfigId > 0
                ? $"Branding configuration (ID: {obj.ConfigId}) updated by {actorUserInfo}."
                : $"Branding configuration (ID: {obj.ConfigId}) created by {actorUserInfo}.";

            AddActivityLog(action, "Branding Configuration", details, obj.EncUserID);

            return obj;
        }


        public bool DeleteBrandingConfigurationById(BrandingConfigurationsDTO obj)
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

            // Get the branding config being deleted
            var brandingConfig = _brandingConfigurationRepository
                .GetList(Database.MAIN, BrandConfigurationsDAO.GetBrandingConfigurationById, new { ConfigId = obj.ConfigId })
                .FirstOrDefault();

            if (brandingConfig == null)
                return false;

            string deletedConfigInfo = $"Branding: {brandingConfig.Application_name}, Config ID: {brandingConfig.Config_id}";

            string details = $"Branding configuration '{deletedConfigInfo}' was deleted by '{actorUserInfo}'.";

            string deleteQuery = string.Format(
                BrandConfigurationsDAO.DeleteBrandingConfigurationQuery,
                obj.ConfigId,
                actorId
            );
            _brandingConfigurationRepository.ExecuteQuery(deleteQuery);

            // Log
            AddActivityLog("DeleteBrandingConfiguration", "Branding Configuration", details, obj.EncUserID);
            _logging.Info($"Branding configuration ID '{obj.ConfigId}' was deleted by '{actorUserInfo}'");

            return true;
        }

        public BrandingConfigurationsDTO GetDefaultBrandingConfiguration()
        {
            // Fetch all active & not-deleted configs once
            var configs = _brandingConfigurationRepository
                .GetList(Database.MAIN, BrandConfigurationsDAO.GetAllBrandingConfigurations)
                .Where(x => x.Is_active == true && x.Is_deleted == false)
                .ToList();

            // First priority: Is_default = true
            var config = configs.FirstOrDefault(x => x.Is_default == true);

            // Fallback: get any active one if default not found
            if (config == null)
                config = configs.FirstOrDefault();

            // If still null, return null
            return config == null
                ? null
                : _mapper.Map<Cs_branding_configuration, BrandingConfigurationsDTO>(config);
        }


        public BrandingConfigurationsDTO LoadBrandingConfigurationById(long id)
        {
            var config = _brandingConfigurationRepository
                .GetList(Database.MAIN, BrandConfigurationsDAO.GetBrandingConfigurationById, new { ConfigId = id })
                .FirstOrDefault();

            return config != null
                ? _mapper.Map<Cs_branding_configuration, BrandingConfigurationsDTO>(config)
                : null;
        }

        public IEnumerable<BrandingConfigurationsDTO> LoadBrandingConfigurationGrid()
        {
            var configs = _brandingConfigurationRepository
                 .GetList(Database.MAIN, BrandConfigurationsDAO.GetAllBrandingConfigurations).ToList();

            return configs.Select(config =>
                _mapper.Map<Cs_branding_configuration, BrandingConfigurationsDTO>(config)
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
