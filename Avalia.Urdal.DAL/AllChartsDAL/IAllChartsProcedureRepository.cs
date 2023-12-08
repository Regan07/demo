using Avalia.Urdal.DTO.Charts;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.AllChartsDAL
{
    public interface IAllChartsProcedureRepository
    {
        List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_ChartByMonth(int orderId);
        List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_ChartByQuater(int orderId);
        List<SalePerformanceModel> GetSalePerformanceChartData();
        List<DashboardSaleModel> GetDashboardSaleData(List<string> Actions);

        List<LeadAndStatusChartItem> GetLeadsChartDataForUserAndAdmin(UserFilter filter);
    }
}
