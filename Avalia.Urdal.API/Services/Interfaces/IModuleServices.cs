using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IModuleServices
    {

        List<SharePointField> GetModulePlaceholders(int module);
        Task<Dictionary<string, object>> GetModuleRecordPlaceholderValues(int module, int recordId, int userId, Dictionary<string, string> properties, int parentModuleId = 0, int parentRecordId = 0);
    }
}
