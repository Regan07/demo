using Avalia.Urdal.DTO.Charts;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.AllChartsDAL
{
    public interface IAllChartsProcedureRepository
    {
        List<OrdersCost_Vs_Earning_Chart> GetOrdersCost_Vs_Earning_Chart(int orderId);
        List<SalePerformanceModel> GetSalePerformanceChartData();
        List<DashboardSaleModel> GetDashboardSaleData(List<string> Actions);
    }
}
