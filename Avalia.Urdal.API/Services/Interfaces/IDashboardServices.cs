using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDashboardServices
    {
        Task<DashboardWrapper> GetDashboard();
        Task<DashboardWidetResult> GetDashboardData(bool fromPwa);
        Task<BarChart> GetOrderData(DashboardOrderFilter filter);
        Task<List<DashboardWidgetViewModel>> GetDashboardWidgets(bool fromPwa);
    }
}
