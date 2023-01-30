using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderDashboardServices
    {
        Task<List<OrderDashboardResult>> GetOrderDashboardData(OrderDashboardRequest model);
        Task<OrderDashboardWidgetChartResult> GetOrderWidgetChartResult(OrderDashboardRequest model);
    }
}
