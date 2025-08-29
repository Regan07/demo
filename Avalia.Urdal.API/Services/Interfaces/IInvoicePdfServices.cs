using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoicePdfServices
    {
        //Task<string> GenerateInvoiceHtmlContent(int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems = null, string locale = null, bool isReminderInvoice = false);

        Task<InvoiceHTMLWithHeaderFooter> GenerateInvoicePdf(Invoice invoiceObj, string fileName, InvoiceAndInvoiceItems invoiceAndInvoiceItems = null, string locale = null, bool isReminderInvoice = false);

        Task<string> GenerateInvoiceHtmlContent(int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems, string locale = null, bool isReminderInvoice = false);
        // Task<string> GeneratePdfReport(Invoice invoiceObj, string content, string fileName, string locale = null);
        InvoiceTotalValues CalculateTotalValues(Invoice invoiceObj, List<InvoiceItem> invoiceItems);

        Task<string> Test_AppendTenantNameToInvoiceFileName(string fileName);

        Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId);
        Task<string> AppendTenantNameToInvoiceFileName(string fileName, Invoice invoiceObj);
    }
}
