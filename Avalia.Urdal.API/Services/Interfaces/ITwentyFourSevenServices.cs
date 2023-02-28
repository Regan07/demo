using Avalia.Urdal.API._24SevenIntegration.AccountReference;
using Avalia.Urdal.API._24SevenIntegration.AuthReference;
using Avalia.Urdal.API._24SevenIntegration.ClientReference;
using Avalia.Urdal.API._24SevenIntegration.CompanyReference;
using Avalia.Urdal.API._24SevenIntegration.InvoiceReference;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITwentyFourSevenServices
    {
        Task<TwentyFourSevenConfiguration> Authenticate(TwentyFourSevenConfiguration authModel);
        Task<List<TwentyFourSevenTenant>> GetIndentities(TwentyFourSevenConfiguration model);
        Task<List<AccountingGroup>> GetSaleTypes();
        Task<Company[]> GetCompanies();
        Task<TaxCodeElement[]> GetTaxCodes();
        Task<Company> SyncCustomer(Customer customer);
        Task DeleteCustomer(List<Customer> customers);
        //Task<int> CreateInvoiceJournal(List<Invoice> invoices);
        Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems);
        Task<_24SevenIntegration.ProductService.Product> SyncProduct(DAL.Models.Product product);

        Task<_24SevenIntegration.ProductService.Product> SyncWorkTypeAsProduct(WorkType product);

        Task<int> GetLastInvoiceNumber();

        Task SyncAllCustomersFrom24_7IntoDigitool();
        Task SyncAllProductsFrom24_7IntoDigitool();
    }
}
