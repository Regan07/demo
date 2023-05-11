using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoicePdfServices
    {
        Task<string> GenerateInvoiceHtmlContent(int orderId, int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems);
        Task<string> GeneratePdfReport(Invoice invoiceObj, string content, string fileName);
        InvoiceTotalValues CalculateTotalValues(List<InvoiceItem> invoiceItems);
    }
}
