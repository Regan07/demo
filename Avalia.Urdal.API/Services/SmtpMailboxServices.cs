using Avalia.Urdal.BLL.Models;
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
        public SmtpMailboxServices(
            ISmtpConfiguration smtpConfiguration,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _smtpConfiguration = smtpConfiguration;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public SmtpMailboxServices(ISmtpConfiguration smtpConfiguration, IConfiguration configuration, string dbName)
        {
            _smtpConfiguration = smtpConfiguration;

            if (!string.IsNullOrEmpty(dbName))
            {
                _systemConfigurationRepository = new DBRepository<SystemConfiguration>(configuration, dbName);
            }
            else
            {
                _systemConfigurationRepository = null;
            }
        }

        public async Task<SmtpConfiguration> GetSmtpConfiguration()
        {
            var serialized = JsonConvert.SerializeObject(_smtpConfiguration);
            SmtpConfiguration smtpConfiguration = JsonConvert.DeserializeObject<SmtpConfiguration>(serialized);

            if (_systemConfigurationRepository != null)
            {
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
                {
                    smtpConfiguration.From = systemConfig.FromEmailAddress;
                }
            }
            return smtpConfiguration;
        }

    }
}
