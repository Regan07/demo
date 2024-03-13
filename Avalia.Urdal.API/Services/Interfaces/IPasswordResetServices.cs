using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPasswordResetServices
    {
        Task SendPasswordSetLink(SystemUser user, bool fromPwa, bool forCustomerPortal = false);
    }
}
