using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Avalia.Urdal.API.ServiceRegistrations
{
    public static class RegisterBLLServicesExtension
    {
        public static void RegisterBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IOrderStatusListRepository, OrderStatusListRepository>();
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IOrderTypeServices, OrderTypeServices>();
            services.AddScoped<ICachingServices, CachingServices>();
        }
    }
}
