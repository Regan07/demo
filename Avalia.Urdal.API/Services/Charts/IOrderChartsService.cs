using Avalia.Urdal.DTO.Charts;
namespace Avalia.Urdal.API.Services.Charts
{
    public interface IOrderChartsService
    {
        Base_ChartJsonData GetOrdersCostVsEarningChartByMonth(int orderId, string language);
        Base_ChartJsonData GetOrdersCostVsEarningChartByQuater(int orderId, string language);
        Base_ChartJsonData GetSalePerformanceChartData(string language);
        Base_DonutChartJsonData GetTopProductsSaleChartData();
    }
}
