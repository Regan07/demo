using AutoMapper;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Services
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Equipment, EquipmentViewModel>();
            CreateMap<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId, EquipmentViewModel>();
            CreateMap<Equipment, EquipmentViewWithBuilding>();
            CreateMap<Invoice, InvoiceHistory>();
            CreateMap<InvoiceItem, InvoiceItemHistory>();
            CreateMap<InvoiceHistory, InvoiceHistoryView>();
            CreateMap<InvoiceItemHistory, InvoiceItemHistoryView>();
            CreateMap<OrderOverview, InvoiceItem>();
            CreateMap<InvoiceItem, OrderOverview>();
            CreateMap<InvoiceActivity, InvoiceActivityReportResult>();
            CreateMap<User, EmployeeViewModel>();
            CreateMap<DrainFill, DrainFillHistory>();
            CreateMap<DrainFill, DrainFillViewModel>();
            CreateMap<Building, CustomerRelateBuildingModel>();
            CreateMap<Event, EventViewModel>();
            CreateMap<TripletexOrderLine, TripletexOrderLineForUpdate>();
            CreateMap<TripletexOrder, TripletexOrderWithOrderLines>();
            CreateMap<Tenant, TenantViewModel>();
            CreateMap<TenantViewModel, Tenant>();
            CreateMap<ResourcePlanning, ResourcePlanningViewModel>();
            CreateMap<ResourcePlanningViewModel, ResourcePlanning>();
            CreateMap<OrderPlan, ResourcePlanningViewModel>();
            CreateMap<OrderPlan, OrderPlanViewModel>();
            CreateMap<OfferProduct, OrderProduct>();
            CreateMap<OfferOrderOverview, OrderOverview>();
            CreateMap<OrderProduct, OfferProduct>();
            CreateMap<OrderOverview, OfferOrderOverview>();
            CreateMap<Project, ProjectSimplifiedModel>();
            CreateMap<ProductSupplier, ProductSupplierViewModel>();
            CreateMap<WarehouseReceivedOrder, WarehouseReceivedOrderViewModel>();
            CreateMap<WarehouseAdjustOrder, WarehouseAdjustOrderViewModel>();
            CreateMap<StockPaginationResult, StockWrapper>();
            CreateMap<SystemConfiguration, SystemConfigViewModel>();
            CreateMap<AzureStorageSetting, AzureStorageSettingViewModel>();
            CreateMap<PackingList, PackingListViewModel>();
            CreateMap<OrderImage, OfferImage>();
            CreateMap<OfferImage, OrderImage>();
            CreateMap<OfferEarningAndDiscount, OrderEearningAndDiscount>();
            CreateMap<OrderEearningAndDiscount, OfferEarningAndDiscount>();
            CreateMap<OrderEquipment, OfferEquipment>();
            CreateMap<OfferEquipment, OrderEquipment>();
            CreateMap<CustomerEearningAndDiscount, OfferEarningAndDiscount>();
            CreateMap<OfferEarningAndDiscount, CustomerEearningAndDiscount>();
            CreateMap<OrderBuilding, OfferBuilding>();
            CreateMap<OfferBuilding, OrderBuilding>();
            CreateMap<OrderPriceRequest, OrderPriceRequestViewModel>();
            CreateMap<Budget, BudgetViewModel>();
            CreateMap<Product, ProductSearchModel>();
            CreateMap<ProductSearchModel, Product>();
            CreateMap<ProjectsBudgetDashboardOverviewModel, BudgetViewModel>();
            CreateMap<OrderChecklist, AllModuleChecklistCommonModule>();
            CreateMap<OfferChecklist, AllModuleChecklistCommonModule>();
            CreateMap<AllModuleChecklistCommonModule, OrderChecklist>();
            CreateMap<AllModuleChecklistCommonModule, OfferChecklist>();
            CreateMap<Tenant, TenantWithMigrationCount>();
            CreateMap<DiscountGroup, ProdcutHourDiscountEarningCommonModel>();
            CreateMap<HourWorktypeDiscountEarning, ProdcutHourDiscountEarningCommonModel>();
            CreateMap<CustomerEearningAndDiscount, OrderEearningAndDiscount>();
            CreateMap<Appointment, AppointmentViewModel>();
            CreateMap<Appointment, AppointmentView>();
            CreateMap<AppointmentView, Appointment>();
            CreateMap<AppointmentOccurrence, AppointmentView>();
            CreateMap<AppointmentView, AppointmentOccurrence>();
            CreateMap<Order, DTO_OrderSimplifiedModelForOrderReport>();
            CreateMap<BudgetViewModel, BudgetViewModelWithAndProjectName>();
            CreateMap<BudgetViewModelWithAndProjectName, BudgetViewModel>();
            CreateMap<Order, OrderWithExtraProps>();
            CreateMap<Lead, Customer>();
            CreateMap<Product, ProductWithDefaultWarehouseAndLocationId>();
            CreateMap<Product, DTO_ProductSimplifiedModelWithPriceAndVat>();
        }
    }
}
