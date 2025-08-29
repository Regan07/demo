using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICostAccountServices
    {
        Task<string> Export(List<int> ids);
        Task Import(string filePath);
        Task UpdateDefaultListItem(CostAccount obj);
    }
}
