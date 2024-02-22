using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPricesCalculationServices
    {
        Task<InvoiceGrandTotalAndRoundingValueModel> CalculateInvoiceGrandTotalAndRound(int? invoiceCurrencyId, decimal grandInvoiceTotalWithRounding);
    }
}
