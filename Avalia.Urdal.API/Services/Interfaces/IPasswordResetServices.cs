using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPasswordResetServices
    {
        void SendPasswordSetLink(SystemUser user, bool fromPwa, bool forCustomerPortal = false);
    }
}
