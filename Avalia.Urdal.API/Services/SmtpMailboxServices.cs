using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.IdentityModel.Tokens;
using Avalia.Urdal.DAL.DBBackgroundActions;
using System;

namespace Avalia.Urdal.API.Services
{
    public class SmtpMailboxServices : ISmtpMailboxServices
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<OwnSmtpConfiguration> _ownSmtpConfigurationRepository;
        public SmtpMailboxServices(
            ISmtpConfiguration smtpConfiguration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<OwnSmtpConfiguration> ownSmtpConfigurationRepository)
        {
            _smtpConfiguration = smtpConfiguration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigurationRepository = systemConfigurationRepository;
            _ownSmtpConfigurationRepository = ownSmtpConfigurationRepository;
        }

        public SmtpMailboxServices(ISmtpConfiguration smtpConfiguration, 
                                IConfiguration configuration,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                IConnectionStringProvider connectionStringProvider,
                                Tenant tenant)
        {
            _smtpConfiguration = smtpConfiguration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;

            if (tenant != null && !string.IsNullOrEmpty(tenant.DBName))
            {
                _systemConfigurationRepository = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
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

                //as per #25213
                if (systemConfig != null && (systemConfig.AllowMailSending == null || systemConfig.AllowMailSending == false))
                {
                    throw new Exception("Epost kan ikke sendes. Mangelful oppsett. Ta kontakt med support support@avalia.no");
                }
                // Commenting this since we handle mail sending with SMTP2GO API!

                //if (systemConfig != null && systemConfig.UseOwnSmtp == true)
                //{
                //    var ownConfig = await _ownSmtpConfigurationRepository.GetSingle(x => x.Id != 0);
                //    if (ownConfig != null)
                //    {
                //        var serializedSMTP = JsonConvert.SerializeObject(ownConfig);
                //        smtpConfiguration = JsonConvert.DeserializeObject<SmtpConfiguration>(serializedSMTP);
                //    }
                //}
                //else
                //{
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
                {
                    smtpConfiguration.From = systemConfig.FromEmailAddress;
                }
                //}
            }
            return smtpConfiguration;
        }

    }
}
