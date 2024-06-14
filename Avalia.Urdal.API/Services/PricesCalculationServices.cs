using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class PricesCalculationServices : IPricesCalculationServices
    {
        private readonly IDBRepository<Currency> _currenciesRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public PricesCalculationServices(IDBRepository<Currency> currenciesRepository,
                                        IConnectionStringProvider connectionStringProvider,
                                        IDBBackgroundActionsManager backgroundActionsManager)
        {
            _currenciesRepository = currenciesRepository;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }
        public PricesCalculationServices(IConfiguration configuration,
                                        IConnectionStringProvider connectionStringProvider,
                                        IDBBackgroundActionsManager backgroundActionsManager, 
                                        ILoggerManager logger, 
                                        Tenant tenant)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _currenciesRepository = new DBRepository<Currency>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public InvoiceGrandTotalAndRoundingValueModel CalculateInvoiceGrandTotalAndRound(bool? dontDoTotalRounding, decimal grandInvoiceTotalWithRounding)
        {
            InvoiceGrandTotalAndRoundingValueModel result = new InvoiceGrandTotalAndRoundingValueModel();
            decimal totalSumRoundedValue = Math.Round(grandInvoiceTotalWithRounding, MidpointRounding.AwayFromZero);
            decimal roundValue = Math.Round(totalSumRoundedValue - grandInvoiceTotalWithRounding, 2, MidpointRounding.AwayFromZero);
            result.GrandTotal = totalSumRoundedValue;
            result.RoundingValue = roundValue;

            if (dontDoTotalRounding != null && dontDoTotalRounding == true)
            {
                //should not do any rounding now
                result.GrandTotal = grandInvoiceTotalWithRounding;
                result.RoundingValue = 0;
            }

            return result;
        }

    }
}
