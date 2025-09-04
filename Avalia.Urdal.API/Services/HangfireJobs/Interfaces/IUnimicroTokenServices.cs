using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IUnimicroTokenServices
    {
        Task RenewAllTenantTokensUsingHangfire();
        // Task RenewTokensUsingHangfire(string dbName);
        Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code);

        Task<UniMicroConfiguration> RenewRefreshToken(UniMicroConfiguration model);
    }
}