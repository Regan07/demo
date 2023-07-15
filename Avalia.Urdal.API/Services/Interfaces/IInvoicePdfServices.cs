using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoicePdfServices
    {
        Task<string> GenerateInvoiceHtmlContent(int orderId, int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems = null, string locale = null, bool isReminderInvoice = false);
        Task<string> GeneratePdfReport(Invoice invoiceObj, string content, string fileName, string locale = null);
        InvoiceTotalValues CalculateTotalValues(List<InvoiceItem> invoiceItems);
    }
}
