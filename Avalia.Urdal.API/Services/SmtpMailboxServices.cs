using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SmtpMailboxServices : ISmtpMailboxServices
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<SmtpConfigurationSetting> _smtpConfigSettingRepository;
        public SmtpMailboxServices(
            ISmtpConfiguration smtpConfiguration,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<SmtpConfigurationSetting> smtpConfigSettingRepository)
        {
            _smtpConfiguration = smtpConfiguration;
            _systemConfigurationRepository = systemConfigurationRepository;
            _smtpConfigSettingRepository = smtpConfigSettingRepository;
        }

        public SmtpMailboxServices(ISmtpConfiguration smtpConfiguration, IConfiguration configuration, string dbName)
        {
            _smtpConfiguration = smtpConfiguration;
            _systemConfigurationRepository = new DBRepository<SystemConfiguration>(configuration, dbName);
        }

        public async Task<SmtpConfiguration> GetSmtpConfiguration()
        {
            var serialized = JsonConvert.SerializeObject(_smtpConfiguration);
            SmtpConfiguration smtpConfiguration = JsonConvert.DeserializeObject<SmtpConfiguration>(serialized);
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
            {
                smtpConfiguration.From = systemConfig.FromEmailAddress;
            }
            // Set api key if not using default config
            var smtpSettingConfig = await _smtpConfigSettingRepository.GetSingle(x => x.Id != 0);
            if (smtpSettingConfig != null && !(bool)smtpSettingConfig.UseDefaultConfiguration && !string.IsNullOrEmpty(smtpSettingConfig.ApiKey))
            {
                smtpConfiguration.ApiKey = smtpSettingConfig.ApiKey;
            }
            return smtpConfiguration;
        }

    }
}
