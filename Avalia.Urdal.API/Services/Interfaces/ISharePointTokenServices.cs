using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointTokenServices
    {
        Task<SharePointCredential> MakeSureCurrentUserTokens();
    }
}
