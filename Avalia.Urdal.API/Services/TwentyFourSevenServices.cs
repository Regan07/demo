using AccountService;
using System.Threading.Tasks;
using static AccountService.AccountServiceSoapClient;

namespace Avalia.Urdal.API.Services
{
    public class TwentyFourSevenServices
    {

        public async Task<TaxCodeElement[]> GetTaxCodes(string sessionId)
        {
            
            AccountServiceSoap accountServices = new AccountServiceSoapClient(EndpointConfiguration.AccountServiceSoap);
            return await accountServices.GetTaxCodeListAsync();
        }
    }
}
