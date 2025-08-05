using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IFikenServices
    {
        Task<FikenConfiguration> GetAccessTokenFromCode(FikenConfiguration model, string code);
        Task<FikenConfiguration> GetAccessTokenFromRefreshToken(FikenConfiguration model);
        Task<List<FikenCompany>> GetListOfCompanies();

        Task<FikenContact> SyncCustomer(Customer customer);
        Task<string> SyncContact(Contact contact);
        Task<string> SyncProduct(Product product);
        Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);

    }
}