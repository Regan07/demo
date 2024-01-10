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
            services.AddScoped<IOfferStatusListServices, OfferStatusListServices>();
            services.AddScoped<IEquipmentCategoryServices, EquipmentCategoryServices>();
            services.AddScoped<IEquipmentTypeServices, EquipmentTypeServices>();
            services.AddScoped<IEquipmentFabricateServices, EquipmentFabricateServices>();
            services.AddScoped<IEquipmentModelServices, EquipmentModelServices>();
            services.AddScoped<IProductTypeServices, ProductTypeServices>();

            services.AddScoped<ICachingServices, CachingServices>();

            //caching services
            services.AddScoped<ICacheServices<OrderType>, CacheServices<OrderType>>();
            services.AddScoped<ICacheServices<OrderStatusList>, CacheServices<OrderStatusList>>();
            services.AddScoped<ICacheServices<User>, CacheServices<User>>();
            services.AddScoped<ICacheServices<ActiveUserModel>, CacheServices<ActiveUserModel>>();

            //new adding
            services.AddScoped<ICacheServices<OfferStatusList>, CacheServices<OfferStatusList>>();

            services.AddScoped<ICacheServices<AbsenceType>, CacheServices<AbsenceType>>();
            services.AddScoped<ICacheServices<WorkType>, CacheServices<WorkType>>();

            services.AddScoped<ICacheServices<AzureStorageSetting>, CacheServices<AzureStorageSetting>>();

            services.AddScoped<ICacheServices<CalendarMeetingState>, CacheServices<CalendarMeetingState>>();
            services.AddScoped<ICacheServices<CalendarMeetingType>, CacheServices<CalendarMeetingType>>();

            //equipment listitems
            services.AddScoped<ICacheServices<EquipmentCategory>, CacheServices<EquipmentCategory>>();
            services.AddScoped<ICacheServices<EquipmentType>, CacheServices<EquipmentType>>();
            services.AddScoped<ICacheServices<EquipmentFabricate>, CacheServices<EquipmentFabricate>>();
            services.AddScoped<ICacheServices<EquipmentModel>, CacheServices<EquipmentModel>>();

            //customer listitems


            //product listitems
            services.AddScoped<ICacheServices<ProductType>, CacheServices<ProductType>>();
            services.AddScoped<ICacheServices<ProductGroup>, CacheServices<ProductGroup>>();
            services.AddScoped<ICacheServices<ProductEarningGroup>, CacheServices<ProductEarningGroup>>();
            services.AddScoped<ICacheServices<ProductUnit>, CacheServices<ProductUnit>>();

            //

        }
    }
}
