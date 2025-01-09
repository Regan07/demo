
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IContactServices
    {
        Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj);
        Task<bool> RemoveCustomerPortalAccess(Contact contactObj);
    }
}