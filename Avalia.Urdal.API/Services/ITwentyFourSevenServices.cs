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
        Task<Company[]> GetCompanies(string sessionId);
        Task<Identity[]> GetIndentities(TwentyFourSevenAuthModel model);
        Task<TaxCodeElement[]> GetTaxCodes(string sessionId);
        Task<Company> CreateCompany(string sessionId, TwentyFourSevenCustomerWithAddresses customerWithAddresses);
        Task GetInvoices(string sessionId);
        Task<int> CreateInvoiceJournal(string sessionId, List<TwentyFourSevenInvoice> invoices);
    }
}
