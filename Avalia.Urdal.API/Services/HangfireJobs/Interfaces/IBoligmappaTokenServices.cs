using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IBoligmappaTokenServices
    {
        Task<BoligmappaAuthTokenResponse> GetNewTokenUsingCredentials(BoligmappaConfiguration boligmappaConfiguration);
        BoligmappaConfiguration MapTokenToConfigurationModel(BoligmappaAuthTokenResponse tokenResponse, BoligmappaConfiguration model);
        Task<BoligmappaAuthTokenResponse> GetAccessTokenFromCode(BoligmappaConfiguration model, string code);
        Task<BoligmappaAuthTokenResponse> GetAccessTokenFromRefreshToken(BoligmappaConfiguration boligmappaConfiguration);
    }
}