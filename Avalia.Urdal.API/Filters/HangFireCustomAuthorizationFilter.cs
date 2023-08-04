using Hangfire.Dashboard;

namespace Avalia.Urdal.API.Filters
{
    public class HangFireCustomAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
        }
    }
}
