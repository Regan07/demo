using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoiceServices
    {
        Task<Invoice> CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines);
        Task<bool> CanCreateInvoice(int order_id);

        Task<InvoiceAndInvoiceItems> ConstructVirtualInvoiceAndInvoiceItems(int order_id, List<int> specificOrderLineIds);

        Task<IEnumerable<Invoice>> GetExistingStandardInvoices(int orderId);
        //Invoice CreateInvoiceFromOrder(int id, bool include_hours_and_products);
        Task<Invoice> CreateAkontoInvoice(int order_id);
        // string ExportInvoiceForVisma(List<int> invoiceIds);
        //string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo);
        Task<string> ExportToUni(List<int> invoiceIds);
        Task<string> ExportInvoicesAsExcel(MultipleIntIds ids);
        Task<SharePointIdAndAzurePath> UploadInvoicePdfToDMS(Invoice invoice, string fileName);
        Task<InvoiceAndInvoiceItems> AddOrUpdateInvoiceItems(int invoiceId, InvoiceItemBulkSave items);
        Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId);
        Task<string> GenerateInvoiceHtmlContent(int orderId, int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems);

        Task<Invoice> PerformInvoicePOSTMethod(Invoice obj);
        Task<Invoice> PerformInvoicePUTMethod(Invoice obj, Dictionary<string, object> parameters, string fileName);
        Task CheckIfCreditNoteAndReleaseInvoice(Invoice obj);
        Task ReleaseInvoicedHoursAndOrderlines(int invoiceId);
        InvoiceTotalValues CalculateTotalValues(List<InvoiceItem> invoiceItems);
    }
}
