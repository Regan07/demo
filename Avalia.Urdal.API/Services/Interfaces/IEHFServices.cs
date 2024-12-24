using Avalia.Urdal.DTO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEHFServices
    {
        Task<bool> GenerateEHFInvoiceReport(string webRootPath, InvoiceResultEHF invoice, InvoiceParams invoiceParams);
        Task<bool> CheckIfPaymentMethod1IsEnabled();
        //List<XElement> AddAttachments(List<InvoiceAttachments> InvoiceAttachments, string id);
    }
}
