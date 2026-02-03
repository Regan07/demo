using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IUniMicroServices
    {
        Task<UniMicroActiveUserModel> GetActiveUser();
        // Customer Services
        Task<UniMicroCustomerSupplierSyncResponse> SyncCustomerOrSupplier(Customer customer);
        Task DeleteCustomerOrSupplier(Customer customer);
        // Product Services
        Task<UniMicroProduct> SyncProduct(Product product);
        Task<UniMicroProduct> SyncWorkTypeAsProduct(WorkType product);
        Task DeleteProduct(Product product);
        // Invoice Service
        Task<int> GetLastInvoiceNumber();
        Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);
        // Project Services
        Task<UniMicroProject> SyncProject(Project project);
        Task<UniMicroProject> SyncProjectFromOrder(Order order);
        Task<UniMicroCustomerOrder> SyncOrderFromOrder(Order order);
        Task DeleteProject(Project project);
        // Hours Services
        Task<JournalEntry> SyncHours(List<Hour> hours);
        Task<string> GetSupplierInvoicePreview(int uniMicro_SupplierInvoiceId);

    }
}
