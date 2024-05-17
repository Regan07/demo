using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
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
        public CurrencyServices(IDBRepository<SystemConfiguration> systemConfigRepository,
                                IDBBackgroundActionsManager backgroundActionsManager)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = systemConfigRepository;
        }

        public CurrencyServices(IConfiguration configuration, 
                                IDBBackgroundActionsManager backgroundActionsManager, 
                                string dbName)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, backgroundActionsManager, dbName);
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
