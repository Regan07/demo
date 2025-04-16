using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHubspotServices
    {
        Task CreateOrUpdateCompany(Customer customer);
        Task CreateOrUpdateContact(Contact contact);
        Task CreateOrUpdateProduct(Product product);

        //2-way syncing
        Task HandleCompanyCreated(string hubspotCompanyId, string tenantDomain);
        Task HandleCompanyPropertyChanged(string hubspotCompanyId, string propertyName, string propertyValue);

        Task HandleContactCreated(string hubspotContactId);
        Task HandleContactPropertyChanged(string hubspotContactId, string propertyName, string propertyValue);

        Task HandleProductCreated(string hubspotProductId);
        Task HandleProductPropertyChanged(string hubspotProductId, string propertyName, string propertyValue);

        Task HandleDealStageChange(string hubspotDealId, string newStage, string tenantDomain);
    }
}
