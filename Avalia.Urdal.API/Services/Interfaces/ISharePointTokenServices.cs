using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointTokenServices
    {
        Task<SharePointCredential> MakeSureCurrentUserTokens();
        Task<SharePointCredential> MakeSureUserTokens(string username);
        Task<SharePointSetting> MakeSureSystemUserToken();
    }
}
