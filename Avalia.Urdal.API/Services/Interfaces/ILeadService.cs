using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ILeadService
    {
        Task<string> ExportLeads(List<int> leadIds);
        Task ImportLeads(string filePath);
    }
}
