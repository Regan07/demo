using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ILeadService
    {
        Task<bool> IsCustomerNameExists(int id, string name);
        Task<string> ExportLeads(List<LeadPaginationModel> leads);
        Task<Dictionary<string, List<string>>> ImportLeads(string filePath, bool importOnlyNew);
        Task<bool> AddHistoryAsync(Lead newObj, Lead obj, string action = "");
        Task<string> ExportDuplicateRecordNamesAsExcel(string fileName, List<string> names);
        Task CreateMainAddress(Lead leadObj);

    }
}
