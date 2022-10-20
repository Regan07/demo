using Avalia.Urdal.API._24SevenIntegration.AccountReference;
using Avalia.Urdal.API._24SevenIntegration.AuthReference;
using Avalia.Urdal.API._24SevenIntegration.CompanyReference;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ITwentyFourSevenServices
    {
        Task<TwentyFourSevenConfiguration> Authenticate(TwentyFourSevenConfiguration authModel);
        Task<Identity[]> GetIndentities(TwentyFourSevenAuthModel model);
        Task<Company[]> GetCompanies();
        Task<TaxCodeElement[]> GetTaxCodes();
        Task<Company> CreateCompany(TwentyFourSevenCustomerWithAddresses customerWithAddresses);
        Task GetInvoices();
        Task<int> CreateInvoiceJournal(List<TwentyFourSevenInvoice> invoices);
    }
}
