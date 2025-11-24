using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderOverviewUtilityServices : IOrderOverviewUtilityServices
    {

        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;

        public OrderOverviewUtilityServices(
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository)
        {
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
        }

        public OrderOverviewUtilityServices(IConfiguration configuration,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    Tenant tenant)
        {

            _currencyRepository = new DBRepository<Currency>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
        }

        public async Task<List<InvoiceItem>> CalculateInvoiceMVANOK(List<InvoiceItem> invoiceItems, int invoiceCurrencyId)
        {
            decimal mvaNok = 0.0m;

            decimal previousRate = 0;
            if (invoiceCurrencyId != 0)
            {
                var previousRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == invoiceCurrencyId);
                var previousCurrencyList = previousRates.OrderByDescending(x => x.ValidFrom).ToList();
                var prevExchangeRateObj = previousCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (prevExchangeRateObj != null)
                {
                    previousRate = prevExchangeRateObj.ExchangeRate;
                }

                // Get NOK currency rate
                var nokCurrencyList = await _currencyListRepository.GetSingle(x => x.Name == "NOK");
                if (nokCurrencyList != null)
                {
                    var nokCurrency = await _currencyRepository.GetMultiple(x => x.CurrencyId == nokCurrencyList.Id);
                    var currencyList = nokCurrency.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (currencyExchangeRate != null)
                    {
                        foreach (var invoiceItem in invoiceItems)
                        {
                            var item = CommonHelper.Clone(invoiceItem);
                            item = DoAllSummingForInvoiceItem(invoiceItem, (decimal)previousRate, (decimal)currencyExchangeRate.ExchangeRate);
                        }
                    }
                }
            }
            return invoiceItems;
        }

        public InvoiceItem DoAllSummingForInvoiceItem(InvoiceItem invoiceItem, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0)
        {
            // Skip all calculations for information rows
            if (invoiceItem.IsInformation == true)
            {
                invoiceItem.Qty = 1;
                invoiceItem.Entered_Qty = 1;
                invoiceItem.Base_Price = 0;
                invoiceItem.Net_Price = 0;
                invoiceItem.Price = 0;
                invoiceItem.Sum_Ex_Vat = 0;
                invoiceItem.Cost = 0;
                invoiceItem.DB = 0;
                invoiceItem.DG = 0;
                invoiceItem.Discount = 0;
                invoiceItem.Vat = 0;
                return invoiceItem;
            }

            decimal costPrice = invoiceItem.Net_Price ?? 0;

            decimal salePrice = invoiceItem.Base_Price ?? 0;

            // Currency logic should work only when we add Product
            if ((invoiceItem.Id == 0 || previousCurrencyExchangeRate != 0) && activeCurrencyExchangeRate != 0)
            {
                // It shouldn't be Invoiced && (it should be new product || it can be existing product, since we change the currency on the UI)
                if (previousCurrencyExchangeRate != 0)
                {
                    costPrice *= previousCurrencyExchangeRate;
                    salePrice *= previousCurrencyExchangeRate;
                }
                costPrice /= activeCurrencyExchangeRate;
                salePrice /= activeCurrencyExchangeRate;

                costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                invoiceItem.Net_Price = costPrice;
                invoiceItem.Base_Price = salePrice;
            }

            invoiceItem.Cost = invoiceItem.Qty * costPrice;

            decimal qty = invoiceItem.Qty ?? 0;//to calculate the sum, must consider the to_invoice qty
            decimal vat = invoiceItem.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            if (invoiceItem.Discount == null)
            {
                invoiceItem.Discount = 0;
            }

            var sumExVat = Math.Round(qty * salePrice * (1 - (invoiceItem.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);

            var sumIncVat = sumExVat * (1 + vat);
            var sumVat = sumExVat * vat;
            invoiceItem.Sum_Ex_Vat = sumExVat;
            invoiceItem.Price = sumIncVat;
            if (invoiceItem.Cost != null)
            {
                invoiceItem.DB = invoiceItem.Sum_Ex_Vat - invoiceItem.Cost;
            }
            if (invoiceItem.DB != null)
            {
                if (sumExVat == 0)
                {
                    invoiceItem.DG = 0;
                }
                else
                {
                    invoiceItem.DG = invoiceItem.DB * 100 / sumExVat;
                }
            }

            return invoiceItem;
        }

    }
}
