using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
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

            services.AddScoped<ICachingServices, CachingServices>();

            //caching services
            services.AddScoped<ICacheServices<User>, CacheServices<User>>();
            services.AddScoped<ICacheServices<ActiveUserModel>, CacheServices<ActiveUserModel>>();
            services.AddScoped<IUserServices, UserServices>();

            services.AddScoped<ICacheServices<BookingStatus>, CacheServices<BookingStatus>>();
            services.AddScoped<IBookingStatusServices, BookingStatusServices>();

            services.AddScoped<ICacheServices<ChecklistCategory>, CacheServices<ChecklistCategory>>();
            services.AddScoped<IChecklistCategoryServices, ChecklistCategoryServices>();

            services.AddScoped<ICacheServices<ChecklistPeriod>, CacheServices<ChecklistPeriod>>();
            services.AddScoped<IChecklistPeriodServices, ChecklistPeriodServices>();

            services.AddScoped<ICacheServices<ChemicalListCategory>, CacheServices<ChemicalListCategory>>();
            services.AddScoped<IChemicalListCategoryServices, ChemicalListCategoryServices>();

            services.AddScoped<ICacheServices<ChemicalListRisk>, CacheServices<ChemicalListRisk>>();
            services.AddScoped<IChemicalListRiskServices, ChemicalListRiskServices>();

            services.AddScoped<ICacheServices<ChemicalListDanger>, CacheServices<ChemicalListDanger>>();
            services.AddScoped<IChemicalListDangerServices, ChemicalListDangerServices>();

            services.AddScoped<ICacheServices<CustomerSaleType>, CacheServices<CustomerSaleType>>();
            services.AddScoped<ICustomerSaleTypeServices, CustomerSaleTypeServices>();

            //delivery terms
            services.AddScoped<ICacheServices<DeliveryTerm>, CacheServices<DeliveryTerm>>();
            services.AddScoped<IDeliveryTermServices, DeliveryTermServices>();

            // department
            services.AddScoped<ICacheServices<BookingStatus>, CacheServices<BookingStatus>>();
            services.AddScoped<ICacheServices<Department>, CacheServices<Department>>();
            services.AddScoped<IDepartmentServices, DepartmentServices>();

            //order listitems
            services.AddScoped<ICacheServices<OrderType>, CacheServices<OrderType>>();
            services.AddScoped<IOrderTypeServices, OrderTypeServices>();

            services.AddScoped<ICacheServices<OrderStatusList>, CacheServices<OrderStatusList>>();
            services.AddScoped<IOrderStatusListRepository, OrderStatusListRepository>();

            services.AddScoped<ICacheServices<OrderCategory>, CacheServices<OrderCategory>>();
            services.AddScoped<IOrderCategoryServices, OrderCategoryServices>();

            services.AddScoped<ICacheServices<OrderStandard>, CacheServices<OrderStandard>>();
            services.AddScoped<IOrderStandardServices, OrderStandardServices>();

            services.AddScoped<ICacheServices<ChecklistDefault>, CacheServices<ChecklistDefault>>();
            services.AddScoped<IChecklistDefaultServices, ChecklistDefaultServices>();

            //offer listitems
            services.AddScoped<ICacheServices<OfferType>, CacheServices<OfferType>>();
            services.AddScoped<IOfferTypeServices, OfferTypeServices>();

            services.AddScoped<ICacheServices<OfferStatusList>, CacheServices<OfferStatusList>>();
            services.AddScoped<IOfferStatusListServices, OfferStatusListServices>();

            //Hour
            services.AddScoped<ICacheServices<AbsenceType>, CacheServices<AbsenceType>>();
            services.AddScoped<IAbsenceTypeServices, AbsenceTypeServices>();

            services.AddScoped<ICacheServices<WorkType>, CacheServices<WorkType>>();

            services.AddScoped<ICacheServices<HourAddition>, CacheServices<HourAddition>>();
            services.AddScoped<IHourAdditionServices, HourAdditionServices>();

            //azure
            services.AddScoped<ICacheServices<AzureStorageSetting>, CacheServices<AzureStorageSetting>>();

            //sharepoint
            services.AddScoped<ICacheServices<SharePointSetting>, CacheServices<SharePointSetting>>();

            //Appointment
            services.AddScoped<ICacheServices<CalendarMeetingState>, CacheServices<CalendarMeetingState>>();
            services.AddScoped<ICalendarMeetingStateServices, CalendarMeetingStateServices>();

            services.AddScoped<ICacheServices<CalendarMeetingType>, CacheServices<CalendarMeetingType>>();
            services.AddScoped<ICalendarMeetingTypeServices, CalendarMeetingTypeServices>();

            //equipment listitems

            services.AddScoped<ICacheServices<EquipmentArea>, CacheServices<EquipmentArea>>();
            services.AddScoped<IEquipmentAreaServices, EquipmentAreaServices>();

            services.AddScoped<ICacheServices<EquipmentDetail>, CacheServices<EquipmentDetail>>();
            services.AddScoped<IEquipmentDetailServices, EquipmentDetailServices>();

            services.AddScoped<ICacheServices<EquipmentCategory>, CacheServices<EquipmentCategory>>();
            services.AddScoped<IEquipmentCategoryServices, EquipmentCategoryServices>();

            services.AddScoped<ICacheServices<EquipmentStatusList>, CacheServices<EquipmentStatusList>>();
            services.AddScoped<IEquipmentStatusListServices, EquipmentStatusListServices>();

            services.AddScoped<ICacheServices<EquipmentOwnStatusList>, CacheServices<EquipmentOwnStatusList>>();
            services.AddScoped<IEquipmentOwnStatusListServices, EquipmentOwnStatusListServices>();

            services.AddScoped<ICacheServices<EquipmentType>, CacheServices<EquipmentType>>();
            services.AddScoped<IEquipmentTypeServices, EquipmentTypeServices>();

            services.AddScoped<ICacheServices<EquipmentFabricate>, CacheServices<EquipmentFabricate>>();
            services.AddScoped<IEquipmentFabricateServices, EquipmentFabricateServices>();

            services.AddScoped<ICacheServices<EquipmentModel>, CacheServices<EquipmentModel>>();
            services.AddScoped<IEquipmentModelServices, EquipmentModelServices>();
            
            services.AddScoped<ICacheServices<Refrigerant>, CacheServices<Refrigerant>>();
            services.AddScoped<IRefrigerantServices, RefrigerantServices>();

           

            // event table 
            services.AddScoped<ICacheServices<EventCategory>, CacheServices<EventCategory>>();
            services.AddScoped<IEventCategoryServices, EventCategoryServices>();

            services.AddScoped<ICacheServices<EventLocation>, CacheServices<EventLocation>>();
            services.AddScoped<IEventLocationServices, EventLocationServices>();

            services.AddScoped<ICacheServices<EventStatusList>, CacheServices<EventStatusList>>();
            services.AddScoped<IEventStatusListServices, EventStatusListServices>();

            services.AddScoped<ICacheServices<EventType>, CacheServices<EventType>>();
            services.AddScoped<IEventTypeServices, EventTypeServices>();

            //Internal equipment listitems
            services.AddScoped<ICacheServices<InternalEquipmentCategory>, CacheServices<InternalEquipmentCategory>>();
            services.AddScoped<IInternalEquipmentCategoryServices, InternalEquipmentCategoryServices>();

            services.AddScoped<ICacheServices<InternalEquipmentType>, CacheServices<InternalEquipmentType>>();
            services.AddScoped<IInternalEquipmentTypeServices, InternalEquipmentTypeServices>();

            services.AddScoped<ICacheServices<InternalEquipmentFabricate>, CacheServices<InternalEquipmentFabricate>>();
            services.AddScoped<IInternalEquipmentFabricateServices, InternalEquipmentFabricateServices>();

            services.AddScoped<ICacheServices<InternalEquipmentModel>, CacheServices<InternalEquipmentModel>>();
            services.AddScoped<IInternalEquipmentModelServices, InternalEquipmentModelServices>();

            //customer listitems
            services.AddScoped<ICacheServices<CustomerIndustry>, CacheServices<CustomerIndustry>>();
            services.AddScoped<ICustomerIndustryServices, CustomerIndustryServices>();

            services.AddScoped<ICacheServices<CustomerPriority>, CacheServices<CustomerPriority>>();
            services.AddScoped<ICustomerPriorityServices, CustomerPriorityServices>();

            services.AddScoped<ICacheServices<CustomerShipment>, CacheServices<CustomerShipment>>();
            services.AddScoped<ICustomerShipmentServices, CustomerShipmentServices>();

            

            //expense payment types
            services.AddScoped<ICacheServices<ExpensePaymentType>, CacheServices<ExpensePaymentType>>();
            services.AddScoped<IExpensePaymentTypeServices, ExpensePaymentTypeServices>();

            
            //inspection control types
            services.AddScoped<ICacheServices<InspectionControlType>, CacheServices<InspectionControlType>>();
            services.AddScoped<IInspectionControlTypeServices, InspectionControlTypeServices>();

            //inspection work types
            services.AddScoped<ICacheServices<InspectionWorkType>, CacheServices<InspectionWorkType>>();
            services.AddScoped<IInspectionWorkTypeServices, InspectionWorkTypeServices>();

            //expertise subtypes
            services.AddScoped<ICacheServices<ExpertiseSubtype>, CacheServices<ExpertiseSubtype>>();
            services.AddScoped<IExpertiseSubtypeServices, ExpertiseSubtypeServices>();

            //expertise types
            services.AddScoped<ICacheServices<ExpertiseType>, CacheServices<ExpertiseType>>();
            services.AddScoped<IExpertiseTypeServices, ExpertiseTypeServices>();

            //field of expertise
            services.AddScoped<ICacheServices<FieldOfExpertise>, CacheServices<FieldOfExpertise>>();
            services.AddScoped<IFieldOfExpertiseServices, FieldOfExpertiseServices>();

            //hse circles
            services.AddScoped<ICacheServices<HSECircle>, CacheServices<HSECircle>>();
            services.AddScoped<IHSECircleServices, HSECircleServices>();

            services.AddScoped<ICacheServices<LeadStatus>, CacheServices<LeadStatus>>();
            services.AddScoped<ILeadStatusServices, LeadStatusServices>();

            services.AddScoped<ICacheServices<LeadSecondaryStatus>, CacheServices<LeadSecondaryStatus>>();
            services.AddScoped<ILeadSecondaryStatusServices, LeadSecondaryStatusServices>();


            services.AddScoped<ICacheServices<MaterialSetting>, CacheServices<MaterialSetting>>();
            services.AddScoped<IMaterialSettingServices, MaterialSettingServices>();

            services.AddScoped<ICacheServices<MeasureStatusList>, CacheServices<MeasureStatusList>>();
            services.AddScoped<IMeasureStatusListServices, MeasureStatusListServices>();

            services.AddScoped<ICacheServices<PaymentMethod>, CacheServices<PaymentMethod>>();
            services.AddScoped<IPaymentMethodServices, PaymentMethodServices>();

            //payment method bank details
            services.AddScoped<ICacheServices<PaymentMethodBankDetail>, CacheServices<PaymentMethodBankDetail>>();
            services.AddScoped<IPaymentMethodBankDetailServices, PaymentMethodBankDetailServices>();

            services.AddScoped<ICacheServices<ProductTax>, CacheServices<ProductTax>>();
            services.AddScoped<IProductTaxServices, ProductTaxServices>();


            services.AddScoped<ICacheServices<ProjectStatusList>, CacheServices<ProjectStatusList>>();
            services.AddScoped<IProjectStatusListServices, ProjectStatusListServices>();


            //product listitems
            services.AddScoped<ICacheServices<ProductType>, CacheServices<ProductType>>();
            services.AddScoped<IProductTypeServices, ProductTypeServices>();

            services.AddScoped<ICacheServices<ProductGroup>, CacheServices<ProductGroup>>();

            services.AddScoped<ICacheServices<ProductEarningGroup>, CacheServices<ProductEarningGroup>>();
            services.AddScoped<IProductEarningGroupServices, ProductEarningGroupServices>();

            services.AddScoped<ICacheServices<ProductUnit>, CacheServices<ProductUnit>>();
            services.AddScoped<IProductUnitServices, ProductUnitServices>();

            services.AddScoped<ICacheServices<IsNewTicket>, CacheServices<IsNewTicket>>();
            services.AddScoped<ICacheServices<TicketStatus>, CacheServices<TicketStatus>>();
            services.AddScoped<ICacheServices<TicketCategory>, CacheServices<TicketCategory>>();
            services.AddScoped<ICacheServices<TicketPriority>, CacheServices<TicketPriority>>();

            // Additional Controllers - Fourth Batch
            services.AddScoped<ICacheServices<RentalType>, CacheServices<RentalType>>();
            services.AddScoped<IRentalTypeServices, RentalTypeServices>();

            services.AddScoped<ICacheServices<ServiceContractType>, CacheServices<ServiceContractType>>();
            services.AddScoped<IServiceContractTypeServices, ServiceContractTypeServices>();

            services.AddScoped<ICacheServices<ShiftSetting>, CacheServices<ShiftSetting>>();
            services.AddScoped<IShiftSettingServices, ShiftSettingServices>();

            services.AddScoped<ICacheServices<Shipment>, CacheServices<Shipment>>();
            services.AddScoped<IShipmentServices, ShipmentServices>();

            services.AddScoped<ICacheServices<TaskType>, CacheServices<TaskType>>();
            services.AddScoped<ITaskTypeServices, TaskTypeServices>();

            services.AddScoped<ICacheServices<TimeRange>, CacheServices<TimeRange>>();
            services.AddScoped<ITimeRangeServices, TimeRangeServices>();

            services.AddScoped<ICacheServices<ToDoStatusType>, CacheServices<ToDoStatusType>>();
            services.AddScoped<IToDoStatusTypeServices, ToDoStatusTypeServices>();

            services.AddScoped<ICacheServices<UserRole>, CacheServices<UserRole>>();
            services.AddScoped<IUserRoleServices, UserRoleServices>();

            services.AddScoped<ICacheServices<WarehouseOrderSegment>, CacheServices<WarehouseOrderSegment>>();
            services.AddScoped<IWarehouseOrderSegmentServices, WarehouseOrderSegmentServices>();

            services.AddScoped<ICacheServices<WarehouseOrderType>, CacheServices<WarehouseOrderType>>();
            services.AddScoped<IWarehouseOrderTypeServices, WarehouseOrderTypeServices>();
            //

        }
    }
}
