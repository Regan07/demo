using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ISharePointSettingAndCredentialServices
    {
        Task<string> GetSystemAuthToken();
        Task<SharePointCredential> GetUserAccessToken(string userName);
    }
}
