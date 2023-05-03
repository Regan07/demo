using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IUniMicroServices
    {
        Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code);
        Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model);
        Task<UniMicroActiveUserModel> GetActiveUser();
        // Customer Services
        Task<UniMicroCustomerModel> SyncCustomer(Customer customer);
        Task DeleteCustomer(Customer customer);
        // Product Services
        Task<UniMicroProduct> SyncProduct(Product product);
        Task<UniMicroProduct> SyncWorkTypeAsProduct(WorkType product);
        Task DeleteProduct(Product product);
        // Invoice Service
        Task<int> GetLastInvoiceNumber();
        Task<UniMicroInvoiceResponse> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);
        // Project Services
        Task<UniMicroProject> SyncProject(Project project);
        Task<UniMicroProject> SyncProjectFromOrder(Order order);
        Task DeleteProject(Project project);

    }
}
