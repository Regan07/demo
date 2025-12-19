using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface IUserAccessService
    {
        Task<string> GetUserCertificateNumber(int userId);
        Task<UserMenusResponse> GetUserMenusForWeb(int userId);
        UserMobileAppMenusResponse GetUserMenusFor_MobileWeb(string language);
    }
}
