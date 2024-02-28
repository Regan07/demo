using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ISharepointTokenRenewalServices
    {
        Task RenewAllTenantTokensUsingHangfire();
    }
}