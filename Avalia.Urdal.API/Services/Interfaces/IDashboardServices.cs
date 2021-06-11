using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDashboardServices
    {
        DashboardWrapper GetDashboard();
        DashboardWidetResult GetDashboardData(bool fromPwa);
        BarChart GetOrderData(DashboardOrderFilter filter);
    }
}
