using Avalia.Urdal.DTO.Charts;
namespace Avalia.Urdal.API.Services.Charts
{
    public interface IOrderChartsService
    {
        OrdersCost_Vs_Earning_ChartJsonData GetOrdersCostVsEarningChart(int orderId,int year,string language);
    }
}
