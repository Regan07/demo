using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDashboardServices
    {
        Task<DashboardWrapper> GetDashboard();
        Task<DashboardWidetResult> GetDashboardData(bool fromPwa);
        Task<BarChart> GetOrderData(DashboardOrderFilter filter);
        Task<List<DashboardWidgetViewModel>> GetDashboardWidgets(bool fromPwa);
        Task<PcKasseDashboard> GetPcKasseDashboardAsync(PcKasseFilterModel pcKasseFilterModel);
        Task<Base_ChartJsonData> GetLeadsChartDataForUserAndAdmin(UserFilter filter);
        Task<List<LeadsStatusByResponsible>> GetLeadsChartData(UserFilter filter);
        Task<List<RecordsByStatus>> GetLeadCallHistoryForChart(ViewTypeDatePeriodFilterModel filter);
    }
}
