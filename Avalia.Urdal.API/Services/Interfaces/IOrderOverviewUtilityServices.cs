using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderOverviewUtilityServices
    {
        Task<List<InvoiceItem>> CalculateInvoiceMVANOK(List<InvoiceItem> invoiceItems, int invoiceCurrencyId);
        InvoiceItem DoAllSummingForInvoiceItem(InvoiceItem invoiceItem, decimal previousCurrencyExchangeRate, decimal activeCurrencyExchangeRate);

    }
}
