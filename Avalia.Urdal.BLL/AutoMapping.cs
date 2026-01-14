using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL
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
            CreateMap<PortalUserLogin, SystemUser>();
            CreateMap<SystemUser, User>();
            CreateMap<Lead, Customer>();
            CreateMap<Product, ProductWithDefaultWarehouseAndLocationId>();
            CreateMap<Lead, LeadPaginationModel>();
            CreateMap<Product, DTO_ProductSimplifiedModelWithPriceAndVat>();
            CreateMap<ProductionOrderItemHistory, ProductionOrderItemHistoryViewModel>();
            CreateMap<User, ActiveUserModel>();
            CreateMap<EquipmentRefrigerantDetail, EquipmentRefrigerantDetailViewModel>();
            CreateMap<UnitMatrix, UnitMatrixViewModel>();
            CreateMap<OrderOverviewViewModel, OrderOverviewViewModelForRentalApprovalPage>();
            CreateMap<CommonSetting, CommonSettingForInvoiceRendering>();
            CreateMap<TripletexSupplierProduct, TripletexSupplierProductWithReSaleProduct>();
            CreateMap<Hour, HourView>();
            CreateMap<InvoicePaginationModel, InvoiceReportModelPerInvoiceRow>();
            CreateMap<ToDo, TaskView>();
            CreateMap<InvoiceItem, InvoiceItemForNordea>();
            CreateMap<WarehouseReceivedOrder, WarehouseReceivedOrderWrapperForCost>();
            CreateMap<OrderOverview, ToPickProducts>();
            CreateMap<OrderOverview, PickedProducts>();
            CreateMap<DigiQuipActionCreateModel, DigiQuipAction>();
            CreateMap<DigiQuipAssetWithIdentifiers, DigiQuipAsset>();
            CreateMap<Product, ProductWithWorkflowWIN>();

            CreateMap<Product, ProductPrintWithMeta>();

            CreateMap<StockPickReport, StockPickReportForMail>();
            CreateMap<StockPickReportProduct, StockPickReportForMail>();
            CreateMap<Contact, ContactSimplifiedModel>();
            CreateMap<ShopifyProductVariant, ShopifyVariantModel>();
            CreateMap<MailAttachment, MailAttachmentModel>();

            CreateMap<AvaliaTransparencySupplier, AvaliaTransparencySupplierForUpdate>();
            CreateMap<TripletexCustomer, TripletexSupplier>();

            CreateMap<DAL.Models.Timer, TimerWithDateTimeNow>();

            CreateMap<Order, DTO_OrderSimplifiedModelWithName>();
            CreateMap<DTO_TripletexSupplierInvoiceOrderLines, DTO_TripletexSupplierInvoiceOrderLinesViewModel>();
            
            // Duett carrier mappings
            CreateMap<DuettCarrier, DuettCarrierModelForPostAndPut>()
                .ForMember(dest => dest.carrierId, opt => opt.MapFrom(src => src.id));
            
            // Duett order mappings - convert between models with different carrier types
            // Map all base properties and handle carriers transformation
            CreateMap<DuettOrderModelWithCarriers, DuettOrderForPost>()
                .ForMember(dest => dest.carriers, opt => opt.MapFrom(src => 
                    src.carriers != null 
                        ? src.carriers.Select(c => new DuettCarrierModelForPostAndPut { carrierId = c.id }).ToList() 
                        : null));
        }
    }
}
