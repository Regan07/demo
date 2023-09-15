
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IContactServices
    {
        Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj);
        void InactiveCustomerPortalUser(Contact contactObj);
        Task<bool> DeleteCustomerPortalUser(Contact contactObj);
    }
}