using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBoligmappaServices
    {
        Task<BoligmappaConfiguration> GetAccessTokenFromCode(BoligmappaConfiguration model, string code);
        Task<BoligmappaConfiguration> GetAccessTokenFromRefreshToken(BoligmappaConfiguration model);
    }
}
