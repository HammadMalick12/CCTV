using DTO.DTOs.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Settings
{
    public interface ISMSConfigService
    {
        public SMSConfigurationsDTO AddUpdateSMSConfiguration(SMSConfigurationsDTO obj);
        public IEnumerable<SMSConfigurationsDTO> LoadSMSConfigurationGrid();
        public SMSConfigurationsDTO LoadSMSConfigurationById(long id);
        public bool DeleteSMSConfigurationById(SMSConfigurationsDTO obj);
        public SMSConfigurationsDTO GetDefaultSMSConfiguration();
    }
}
