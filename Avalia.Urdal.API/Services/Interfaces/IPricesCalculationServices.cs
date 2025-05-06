using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPricesCalculationServices
    {
        InvoiceTotalValues CalculateTotalValues(Invoice invoiceObj, List<InvoiceItem> invoiceItems);
        InvoiceGrandTotalAndRoundingValueModel CalculateInvoiceGrandTotalAndRound(bool? dontDoTotalRounding, decimal grandInvoiceTotalWithRounding);
    }
}
