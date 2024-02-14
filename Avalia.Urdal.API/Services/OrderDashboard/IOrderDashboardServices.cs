using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderDashboardServices
    {
        Task<List<OrderDashboardResult>> GetOrderDashboardData(OrderDashboardRequest model);
        Task<OrderDashboardWidgetChartResult> GetOrderWidgetChartResult(OrderDashboardRequest model);
    }
}
