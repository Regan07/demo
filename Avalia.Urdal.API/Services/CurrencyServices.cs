using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CurrencyServices : ICurrencyServices
    {
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        public CurrencyServices(IDBRepository<SystemConfiguration> systemConfigRepository,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                IConnectionStringProvider connectionStringProvider,
                                IDBRepository<CurrencyList> currencyListRepository,
                                IDBRepository<Currency> currencyRepository)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = systemConfigRepository;
            _connectionStringProvider = connectionStringProvider;
            _currencyListRepository = currencyListRepository;
            _currencyRepository = currencyRepository;
        }

        public CurrencyServices(IConfiguration configuration,
                                IConnectionStringProvider connectionStringProvider,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                Tenant tenant)
        {
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<Currency>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<string> GetDefaultCurrency()
        {
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.DefaultCurrency))
            {
                return systemConfig.DefaultCurrency;
            }
            else
            {
                throw new System.Exception("No default currency is set!");
            }
        }

        public async Task<decimal> GetCurrencyConversionRate(string currencyCode)
        {
            decimal conversionRate = 1;
            var currency = await _currencyListRepository.GetSingle(x => x.Name == currencyCode);
            if (currency != null)
            {
                var currencyObjs = await _currencyRepository.GetMultiple(x => x.CurrencyId == currency.Id);
                if (currencyObjs != null && currencyObjs.Any())
                {
                    var currencyList = currencyObjs.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (currencyExchangeRate != null)
                    {
                        conversionRate = currencyExchangeRate.ExchangeRate;
                    }
                }
                else
                {
                    throw new Exception($"Currency {currencyCode} not found in the system.");
                }
            }
            else
            {
                throw new Exception($"Currency {currencyCode} not found in the system.");
            }
            return conversionRate;
        }
    }
}
