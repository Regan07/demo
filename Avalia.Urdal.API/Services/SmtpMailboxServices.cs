using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SmtpMailboxServices : ISmtpMailboxServices
    {
        private readonly IAuthServices _authServices;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        public SmtpMailboxServices(IAuthServices authServices,
            ISmtpConfiguration smtpConfiguration,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _authServices = authServices;
            _smtpConfiguration = smtpConfiguration;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public async Task<ISmtpConfiguration> GetSmtpConfiguration()
        {
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if(systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
            {
                _smtpConfiguration.From = systemConfig.FromEmailAddress;
            }
            return _smtpConfiguration;
        }

    }
}
