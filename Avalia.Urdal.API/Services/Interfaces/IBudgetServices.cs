using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DTO.Charts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBudgetServices
    {
        Task<BudgetViewModel> GetView(int module, int id, int year);
        Task<Budget_ChartJsonData> GetDashboardData(int module, int id, int year);
        Task<BudgetViewModel> GetProjectsBudgetDashboardOverview(int year);
        Task<IEnumerable<BudgetViewModelWithAndProjectName>> GetBudgetReportResult(BudgetReportFilter filterModel);
    }
}
