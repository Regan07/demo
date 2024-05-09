using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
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
        public PricesCalculationServices(IDBRepository<Currency> currenciesRepository)
        {
            _currenciesRepository = currenciesRepository;
        }
        public PricesCalculationServices(IConfiguration configuration, ILoggerManager logger, string dbName)
        {
            _currenciesRepository = new DBRepository<Currency>(configuration, dbName);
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
