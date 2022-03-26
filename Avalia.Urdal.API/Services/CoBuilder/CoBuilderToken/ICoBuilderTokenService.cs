using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken
{
    public interface ICoBuilderTokenService
    {
        Task<string> GetTokenAsync(CoBuilderConfiguration coBuilderConfiguration);
    }
}
