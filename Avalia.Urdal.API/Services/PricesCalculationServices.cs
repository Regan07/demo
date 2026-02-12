using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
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

        public InvoiceTotalValues CalculateTotalValues(Invoice invoiceObj, List<InvoiceItem> invoiceItems)
        {
            InvoiceTotalValues totalValues = new InvoiceTotalValues();
            decimal calculateMVA = 0;
            foreach (var invoiceItem in invoiceItems)
            {
                if (invoiceItem.Parent_Row == null || (invoiceItem.Parent_Row != null && invoiceItem.Parent_Row <= 0))
                {
                    decimal sumExVat = invoiceItem.Sum_Ex_Vat ?? 0;
                    decimal cost = invoiceItem.Cost ?? 0;
                    decimal db = invoiceItem.DB ?? 0;
                    decimal vat = invoiceItem.Vat ?? 0;

                    totalValues.Sum += Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                    totalValues.Cost += Math.Round(cost, 2, MidpointRounding.AwayFromZero);
                    totalValues.DB += Math.Round(db, 2, MidpointRounding.AwayFromZero);
                    calculateMVA += Math.Round(((sumExVat * vat) / 100), 2, MidpointRounding.AwayFromZero);
                }
            }
            totalValues.Mva = calculateMVA;
            totalValues.DG = Math.Round(((totalValues.DB * 100) / (totalValues.Sum > 0 ? totalValues.Sum : 1)), 2, MidpointRounding.AwayFromZero);
            var grandTotal = Math.Round(totalValues.Sum + totalValues.Mva, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, grandTotal);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            totalValues.Rounding_Value = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            totalValues.InvoiceTotal = grandTotal;
            totalValues.DG_Percentage = totalValues.DG;
            return totalValues;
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
