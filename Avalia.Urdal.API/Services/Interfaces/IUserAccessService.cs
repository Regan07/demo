using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface IUserAccessService
    {
        Task<string> GetUserCertificateNumber(int userId);
        Task<UserMenusResponse> GetUserMenusForWeb(int userId);
        Task<UserMobileAppMenusResponse> GetUserMenusFor_MobileWeb(string language);

        Task<string> GenerateIFrameSsoTokenForUserAsync(int userId, string domain, string purpose = "iframe");
    }
}
