using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CurrencyServices : ICurrencyServices
    {
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        public CurrencyServices(IDBRepository<SystemConfiguration> systemConfigRepository)
        {
            _systemConfigRepository = systemConfigRepository;
        }

        public CurrencyServices(IConfiguration configuration, string dbName)
        {
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, dbName);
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
