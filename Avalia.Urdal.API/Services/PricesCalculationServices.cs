using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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

        public async Task<InvoiceGrandTotalAndRoundingValueModel> CalculateInvoiceGrandTotalAndRound(int? invoiceCurrencyId, decimal grandInvoiceTotalWithRounding)
        {
            InvoiceGrandTotalAndRoundingValueModel result = new InvoiceGrandTotalAndRoundingValueModel();
            decimal totalSumRoundedValue = Math.Round(grandInvoiceTotalWithRounding, MidpointRounding.AwayFromZero);
            decimal roundValue = Math.Round(totalSumRoundedValue - grandInvoiceTotalWithRounding, 2, MidpointRounding.AwayFromZero);
            result.GrandTotal = totalSumRoundedValue;
            result.RoundingValue = roundValue;

            if(invoiceCurrencyId != null && invoiceCurrencyId != 0)
            {
                var currencyExchangeRateList = await _currenciesRepository.GetMultiple(x => x.CurrencyId == invoiceCurrencyId);
                if(currencyExchangeRateList != null && currencyExchangeRateList.Count() > 0)
                {
                    var currencyObj = currencyExchangeRateList.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
                    if (currencyObj != null && currencyObj.DontDoRoundingInInvoice != null && currencyObj.DontDoRoundingInInvoice == true)
                    {
                        //should not do any rounding now
                        result.GrandTotal = grandInvoiceTotalWithRounding;
                        result.RoundingValue = 0;
                    }
                }
            }
            
            return result;
        }

    }
}
