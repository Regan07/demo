
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IContactServices
    {
        Task<bool> CreateCustomerPortalUser(Contact contactObj);
        void InactiveCustomerPortalUser(Contact contactObj);
    }
}