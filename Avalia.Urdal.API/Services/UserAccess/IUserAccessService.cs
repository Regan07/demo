using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public interface IUserAccessService
    {
        Task<UserMenusResponse> GetUserMenusForWeb(string language);
        UserMobileAppMenusResponse GetUserMenusFor_MobileWeb(string language);
    }
}
