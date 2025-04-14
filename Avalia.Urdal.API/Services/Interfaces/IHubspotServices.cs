using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHubspotServices
    {
        Task CreateOrUpdateCompany(Customer customer);
        Task CreateOrUpdateContact(Contact contact);
        Task CreateOrUpdateProduct(Product product);
    }
}
