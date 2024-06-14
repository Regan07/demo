using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CurrencyServices : ICurrencyServices
    {
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public CurrencyServices(IDBRepository<SystemConfiguration> systemConfigRepository,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                IConnectionStringProvider connectionStringProvider)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = systemConfigRepository;
            _connectionStringProvider = connectionStringProvider;
        }

        public CurrencyServices(IConfiguration configuration, 
                                IConnectionStringProvider connectionStringProvider,
                                IDBBackgroundActionsManager backgroundActionsManager, 
                                Tenant tenant)
        {
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<string> GetDefaultCurrency()
        {
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if(systemConfig != null && !string.IsNullOrEmpty(systemConfig.DefaultCurrency))
            {
                return systemConfig.DefaultCurrency;
            }
            else
            {
                throw new System.Exception("No default currency is set!");
            }
        }
    }
}
