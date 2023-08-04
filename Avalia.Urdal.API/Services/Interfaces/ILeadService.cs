using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ILeadService
    {
        Task<bool> IsCustomerNameExists(int id, string name);
        Task<string> ExportLeads(List<int> leadIds);
        Task<List<string>> ImportLeads(string filePath);
    }
}
