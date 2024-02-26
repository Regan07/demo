using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPricesCalculationServices
    {
        InvoiceGrandTotalAndRoundingValueModel CalculateInvoiceGrandTotalAndRound(bool? dontDoTotalRounding, decimal grandInvoiceTotalWithRounding);
    }
}
