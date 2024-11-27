using Avalia.Urdal.BLL.Models;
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
        Task<List<RecordsByStatus>> GetLeadsChartData(UserFilter filter);
        Task<List<RecordsByStatus>> GetLeadCallHistoryForChart(ViewTypeDatePeriodFilterModel filter);
        Task<List<RecordsByMailTemplate>> GetMailHistoryByTemplateForChart(ViewTypeDatePeriodFilterModel filter);
        Task<DashboardTopCustomer> GetDashboardForTopCustomers();
        Task<DashboardStoreVsWeb> GetDashboardForStoreVsWeb();
        Task<List<TurnOverReportPerYearForDashboard>> GetDashboardForTurnOverReportForCurrentMonth();
    }
}
