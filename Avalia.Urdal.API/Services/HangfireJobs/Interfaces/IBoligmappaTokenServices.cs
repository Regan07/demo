using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IBoligmappaTokenServices
    {
        Task RenewAllTenantTokensUsingHangfire();
        // Task RenewTokensUsingHangfire(string dbName);
        Task<BoligmappaAuthTokenResponse> GetAccessTokenFromRefreshToken(BoligmappaConfiguration boligmappaConfiguration);
    }
}