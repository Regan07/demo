using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ISalesAccountServices
    {
        Task<string> Export(List<int> ids);
        Task Import(string filePath);
    }
}
