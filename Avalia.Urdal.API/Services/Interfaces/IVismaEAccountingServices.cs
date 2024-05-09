using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaEAccountingServices
    {
        Task<VismaEAccountingConfiguration> GetAccessTokenFromCode(VismaEAccountingConfiguration model, string code);
        Task<VismaEAccountingConfiguration> GetAccessTokenFromRefreshToken(VismaEAccountingConfiguration model);
        Task<VismaEAccountingCompanySettings> GetCompanySettings();
        Task<List<VismaEAccountingTermsOfPayment>> ReadTermsOfPayments();
        Task<List<VismaEAccountingArticleAccountCoding>> ReadArticleAccountCodings();
        Task<List<VismaEAccountingArticleUnit>> ReadArticleUnits();
        Task<VismaEAccountingCustomer> SyncCustomer(Customer customer);
        Task DeleteCustomer(Customer customer);
        Task<VismaEAccountingArticle> SyncProduct(Product product);
        Task DeleteProduct(Product product);
        Task<VismaEAccountingCustomerInvoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);
    }
}
