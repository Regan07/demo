using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IBoligmappaTokenServices
    {
        Task RenewAllTenantTokensUsingHangfire();
        // Task RenewTokensUsingHangfire(string dbName);
        BoligmappaConfiguration MapTokenToConfigurationModel(BoligmappaAuthTokenResponse tokenResponse, BoligmappaConfiguration model);
        Task<BoligmappaAuthTokenResponse> GetAccessTokenFromCode(BoligmappaConfiguration model, string code);
        Task<BoligmappaAuthTokenResponse> GetAccessTokenFromRefreshToken(BoligmappaConfiguration boligmappaConfiguration);
    }
}