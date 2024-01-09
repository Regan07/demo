using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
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

            //caching services
            services.AddScoped<ICacheServices<OrderType>, CacheServices<OrderType>>();
            services.AddScoped<ICacheServices<OrderStatusList>, CacheServices<OrderStatusList>>();
            services.AddScoped<ICacheServices<User>, CacheServices<User>>();
            services.AddScoped<ICacheServices<ActiveUserModel>, CacheServices<ActiveUserModel>>();
        }
    }
}
