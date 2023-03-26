using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInvoiceServices
    {
        Task<Invoice> CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines);
        Task<bool> CanCreateInvoice(int order_id);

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
        Task<List<InvoiceHtmlContentModel>> GenerateInvoiceHtmlContent(int orderId, List<int> invoiceIds);
    }
}
