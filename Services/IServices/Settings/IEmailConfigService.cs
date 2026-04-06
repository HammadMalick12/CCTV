using DTO.DTOs.Settings;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Settings
{
    public interface IEmailConfigService
    {
        public EmailConfigurationsDTO AddUpdateEmailConfiguration(EmailConfigurationsDTO obj);
        public IEnumerable<EmailConfigurationsDTO> LoadEmailConfigurationGrid();
        public EmailConfigurationsDTO LoadEmailConfigurationById(long id);
        public bool DeleteEmailConfigurationById(EmailConfigurationsDTO obj);
        public EmailConfigurationsDTO GetDefaultEmailConfiguration();
    }
}
