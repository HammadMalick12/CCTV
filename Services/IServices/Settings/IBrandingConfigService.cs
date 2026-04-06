using DTO.DTOs.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Settings
{
    public interface IBrandingConfigService
    {
        public Task<BrandingConfigurationsDTO> AddUpdateBrandingConfiguration(BrandingConfigurationsDTO obj);
        public IEnumerable<BrandingConfigurationsDTO> LoadBrandingConfigurationGrid();
        public BrandingConfigurationsDTO LoadBrandingConfigurationById(long id);
        public bool DeleteBrandingConfigurationById(BrandingConfigurationsDTO obj);
        public BrandingConfigurationsDTO GetDefaultBrandingConfiguration();
    }
}
