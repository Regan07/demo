using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SmtpMailboxServices : ISmtpMailboxServices
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        public SmtpMailboxServices(
            ISmtpConfiguration smtpConfiguration,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _smtpConfiguration = smtpConfiguration;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public async Task<SmtpConfiguration> GetSmtpConfiguration()
        {
            var serialized = JsonConvert.SerializeObject(_smtpConfiguration);
            SmtpConfiguration smtpConfiguration = JsonConvert.DeserializeObject<SmtpConfiguration>(serialized);
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if(systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
            {
                smtpConfiguration.From = systemConfig.FromEmailAddress;
            }
            return smtpConfiguration;
        }

    }
}
