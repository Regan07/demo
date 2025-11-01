
using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IGLNService
    {
        Task<int> CalculateCheckDigit(string gln);
        Task<bool> ValidateGLN(string completeGLN);
        Task<string> GenerateCompleteGLN(string baseGLN);
    }
}
