using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderDashboardServices
    {
        List<OrderDashboardResult> GetOrderDashboardData(OrderDashboardRequest model);
        OrderDashboardWidgetChartResult GetOrderWidgetChartResult(OrderDashboardRequest model);
    }
}
