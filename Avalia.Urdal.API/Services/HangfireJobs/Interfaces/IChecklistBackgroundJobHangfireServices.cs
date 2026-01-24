using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IChecklistBackgroundJobHangfireServices
    {
        Task<int> EnqueueBackgroundJob(ChecklistBackgroundJobScheduleModel view, int userId, string dbName);
        Task DeleteExistingBackgroundJobs(string dbName, string checklistId, string fieldUniqueId, List<string> action);
        Task<int> SyncAzureConfigOnChecklistTenant(string dbName = "");
    }
}
