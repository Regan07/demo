using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using Hangfire;
using System.Linq;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class CurrencyHangfireServices : ICurrencyHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;
        private readonly INorgesBankAPIConfiguration _norgesBankConfiguration;

        public CurrencyHangfireServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager,
                                            INorgesBankAPIConfiguration norgesBankConfiguration)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
            _norgesBankConfiguration = norgesBankConfiguration;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task AutoUpdateAllCurrencies()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<CurrencyList> currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Currency> currencyRepository = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        INorgesBankCurrencyServices norgesBankCurrencyServices = new NorgesBankCurrencyServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant, _norgesBankConfiguration);

                        var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);
                        if (systemConfig != null && systemConfig.ShowCurrencyAutoManualUpdate == true && systemConfig.CurrencyAutoUpdate == true)
                        {
                            var norgesCurrencyList = await norgesBankCurrencyServices.ReadCurrencyRates();
                            var currencyList = await currencyListRepository.GetAll();

                            foreach (var currency in currencyList)
                            {
                                var list = await currencyRepository.GetMultiple(x => x.CurrencyId == currency.Id);
                                var orderedList = list.OrderByDescending(x => x.ValidFrom).ToList();
                                var activeCurrency = orderedList.FirstOrDefault(x => x.ValidFrom <= DateTime.Today);

                                if (activeCurrency != null)
                                {
                                    var norgesCurrency = norgesCurrencyList.Find(x => x.CurrencyId == currency.Id);
                                    if (norgesCurrency != null)
                                    {
                                        activeCurrency.ExchangeRate = norgesCurrency.ExchangeRate;
                                        activeCurrency.DontDoRoundingInInvoice = systemConfig.CurrencyDoNotRound;
                                        activeCurrency.NorgesBankLastUpdatedDate = DateTime.Now;
                                        await currencyRepository.Update(activeCurrency);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"Currency update job failed: {ex.Message}");
                throw;
            }
        }
    }
}
