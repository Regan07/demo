using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICostAccountServices
    {
        Task<string> Export(List<int> ids);
        Task Import(string filePath);
    }
}
