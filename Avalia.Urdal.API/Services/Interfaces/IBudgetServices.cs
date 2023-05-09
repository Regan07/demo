using Avalia.Urdal.API.Models;
using Avalia.Urdal.DTO.Charts;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBudgetServices
    {
        Task<BudgetViewModel> GetView(int module, int id, int year);
        Task<Budget_ChartJsonData> GetDashboardData(int module, int id, int year);
        Task<BudgetViewModel> GetProjectsBudgetDashboardOverview(int year);
    }
}
