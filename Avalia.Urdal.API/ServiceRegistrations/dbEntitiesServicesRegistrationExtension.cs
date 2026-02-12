using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.DigitoolCommonModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.DependencyInjection;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.ServiceRegistrations
{
    public static class dbEntitiesServicesRegistrationExtension
    {
        public static void dbEntitiesServicesRegistration_AppServices(this IServiceCollection services)
        {
            services.AddScoped<ITenantDbContextService, TenantDbContextService>();

            //Admin DB entities
            services.AddScoped<IAdminProcedureRepository, AdminProcedureRepository>();
            services.AddScoped<IAdminDBRepository<Tenant>, AdminDBRepository<Tenant>>();
            services.AddScoped<IAdminDBRepository<DigiCareApiConfiguration>, AdminDBRepository<DigiCareApiConfiguration>>();
            services.AddScoped<IAdminDBRepository<SystemUser>, AdminDBRepository<SystemUser>>();
            services.AddScoped<IAdminDBRepository<VismaSignApiConfiguration>, AdminDBRepository<VismaSignApiConfiguration>>();
            services.AddScoped<IAdminDBRepository<DAL.AdminModels.Translation>, AdminDBRepository<DAL.AdminModels.Translation>>();
            services.AddScoped<IAdminDBRepository<SharePointCredential>, AdminDBRepository<SharePointCredential>>();
            services.AddScoped<IAdminDBRepository<DAL.AdminModels.OutlookEventReference>, AdminDBRepository<DAL.AdminModels.OutlookEventReference>>();
            services.AddScoped<IAdminDBRepository<MailSentReference>, AdminDBRepository<MailSentReference>>();
            services.AddScoped<IAdminDBRepository<OpenInvoiceLink>, AdminDBRepository<OpenInvoiceLink>>();
            services.AddScoped<IAdminDBRepository<OpenBookingLink>, AdminDBRepository<OpenBookingLink>>();
            services.AddScoped<IAdminDBRepository<OpenCallbackConfig>, AdminDBRepository<OpenCallbackConfig>>();
            services.AddScoped<IAdminDBRepository<DigiQuipConfig>, AdminDBRepository<DigiQuipConfig>>();
            services.AddScoped<IAdminDBRepository<TenantApiCredential>, AdminDBRepository<TenantApiCredential>>();

            services.AddScoped<IDigitoolCommonDBRepository<PeppolOffline>, DigitoolCommonDBRepository<PeppolOffline>>();

            //customer portal db entities
            services.AddScoped<ICustomerPortalDBRepository<PortalUserLogin>, CustomerPortalDBRepository<PortalUserLogin>>();

            //EF Entities
            //   services.AddScoped<IEFDBRepository<Customer>, EFDBRepository<Customer>>();

            //Tenant DB entities
            services.AddScoped<IDBProcedureRepository, DBProcedureRepository>();

            services.AddScoped<IDBRepository<DAL.Models.Translation>, DBRepository<DAL.Models.Translation>>();
            services.AddScoped<IPDOData<DAL.Models.Translation>, PDOData<DAL.Models.Translation>>();

            services.AddScoped<IDBRepository<SharePointSetting>, DBRepository<SharePointSetting>>();
            services.AddScoped<IPDOData<SharePointSetting>, PDOData<SharePointSetting>>();

            services.AddScoped<IDBRepository<VismaEAccountingConfiguration>, DBRepository<VismaEAccountingConfiguration>>();
            services.AddScoped<IPDOData<VismaEAccountingConfiguration>, PDOData<VismaEAccountingConfiguration>>();

            services.AddScoped<IDBRepository<HSEProcessDiagram>, DBRepository<HSEProcessDiagram>>();
            services.AddScoped<IPDOData<HSEProcessDiagram>, PDOData<HSEProcessDiagram>>();

            services.AddScoped<IDBRepository<UserRunningNumber>, DBRepository<UserRunningNumber>>();
            services.AddScoped<IPDOData<UserRunningNumber>, PDOData<UserRunningNumber>>();

            services.AddScoped<IDBRepository<ShiftSetting>, DBRepository<ShiftSetting>>();
            services.AddScoped<IPDOData<ShiftSetting>, PDOData<ShiftSetting>>();

            services.AddScoped<IDBRepository<AutomatedSmsEntry>, DBRepository<AutomatedSmsEntry>>();
            services.AddScoped<IPDOData<AutomatedSmsEntry>, PDOData<AutomatedSmsEntry>>();

            services.AddScoped<IDBRepository<ChecklistBackgroundJob>, DBRepository<ChecklistBackgroundJob>>();
            services.AddScoped<IPDOData<ChecklistBackgroundJob>, PDOData<ChecklistBackgroundJob>>();

            services.AddScoped<IDBRepository<CustomerChecklist>, DBRepository<CustomerChecklist>>();
            services.AddScoped<IPDOData<CustomerChecklist>, PDOData<CustomerChecklist>>();

            services.AddScoped<IDBRepository<ProductHistory>, DBRepository<ProductHistory>>();
            services.AddScoped<IPDOData<ProductHistory>, PDOData<ProductHistory>>();


            services.AddScoped<IDBRepository<OpenDocument>, DBRepository<OpenDocument>>();
            services.AddScoped<IPDOData<OpenDocument>, PDOData<OpenDocument>>();

            services.AddScoped<IDBRepository<OrderNotificationScheduledJob>, DBRepository<OrderNotificationScheduledJob>>();
            services.AddScoped<IPDOData<OrderNotificationScheduledJob>, PDOData<OrderNotificationScheduledJob>>();

            services.AddScoped<IDBRepository<VismaSignTrack>, DBRepository<VismaSignTrack>>();
            services.AddScoped<IPDOData<VismaSignTrack>, PDOData<VismaSignTrack>>();

            services.AddScoped<IDBRepository<AppointmentSettings>, DBRepository<AppointmentSettings>>();
            services.AddScoped<IPDOData<AppointmentSettings>, PDOData<AppointmentSettings>>();

            services.AddScoped<IDBRepository<TaskModuleSetting>, DBRepository<TaskModuleSetting>>();
            services.AddScoped<IPDOData<TaskModuleSetting>, PDOData<TaskModuleSetting>>();

            services.AddScoped<IDBRepository<UserSignature>, DBRepository<UserSignature>>();
            services.AddScoped<IPDOData<UserSignature>, PDOData<UserSignature>>();

            services.AddScoped<IDBRepository<ProductionProductUsage>, DBRepository<ProductionProductUsage>>();
            services.AddScoped<IPDOData<ProductionProductUsage>, PDOData<ProductionProductUsage>>();

            services.AddScoped<IDBRepository<FirstPageTemplate>, DBRepository<FirstPageTemplate>>();
            services.AddScoped<IPDOData<FirstPageTemplate>, PDOData<FirstPageTemplate>>();

            services.AddScoped<IDBRepository<VismaSignConfiguration>, DBRepository<VismaSignConfiguration>>();
            services.AddScoped<IPDOData<VismaSignConfiguration>, PDOData<VismaSignConfiguration>>();

            services.AddScoped<IDBRepository<BoligmappaFileUploadHistory>, DBRepository<BoligmappaFileUploadHistory>>();
            services.AddScoped<IPDOData<BoligmappaFileUploadHistory>, PDOData<BoligmappaFileUploadHistory>>();

            services.AddScoped<IDBRepository<BoligmappaConfiguration>, DBRepository<BoligmappaConfiguration>>();
            services.AddScoped<IPDOData<BoligmappaConfiguration>, PDOData<BoligmappaConfiguration>>();

            services.AddScoped<IDBRepository<CustomerBoligmappaProperty>, DBRepository<CustomerBoligmappaProperty>>();
            services.AddScoped<IPDOData<CustomerBoligmappaProperty>, PDOData<CustomerBoligmappaProperty>>();

            services.AddScoped<IDBRepository<VismaBusinessApiConfiguration>, DBRepository<VismaBusinessApiConfiguration>>();
            services.AddScoped<IPDOData<VismaBusinessApiConfiguration>, PDOData<VismaBusinessApiConfiguration>>();

            services.AddScoped<IDBRepository<VismaLakksApiConfiguration>, DBRepository<VismaLakksApiConfiguration>>();
            services.AddScoped<IPDOData<VismaLakksApiConfiguration>, PDOData<VismaLakksApiConfiguration>>();

            services.AddScoped<IDBRepository<DashboardWidget>, DBRepository<DashboardWidget>>();
            services.AddScoped<IPDOData<DashboardWidget>, PDOData<DashboardWidget>>();

            services.AddScoped<IDBRepository<FieldOfExpertise>, DBRepository<FieldOfExpertise>>();
            services.AddScoped<IPDOData<FieldOfExpertise>, PDOData<FieldOfExpertise>>();

            services.AddScoped<IDBRepository<ExpertiseProgress>, DBRepository<ExpertiseProgress>>();
            services.AddScoped<IPDOData<ExpertiseProgress>, PDOData<ExpertiseProgress>>();

            services.AddScoped<IDBRepository<OrderBalance>, DBRepository<OrderBalance>>();
            services.AddScoped<IPDOData<OrderBalance>, PDOData<OrderBalance>>();

            services.AddScoped<IDBRepository<TaskType>, DBRepository<TaskType>>();
            services.AddScoped<IPDOData<TaskType>, PDOData<TaskType>>();

            services.AddScoped<IDBRepository<EquipmentSosLog>, DBRepository<EquipmentSosLog>>();
            services.AddScoped<IPDOData<EquipmentSosLog>, PDOData<EquipmentSosLog>>();

            services.AddScoped<IDBRepository<HSEWheel>, DBRepository<HSEWheel>>();
            services.AddScoped<IPDOData<HSEWheel>, PDOData<HSEWheel>>();

            services.AddScoped<IDBRepository<HSECircle>, DBRepository<HSECircle>>();
            services.AddScoped<IPDOData<HSECircle>, PDOData<HSECircle>>();

            services.AddScoped<IDBRepository<BackgroundJob>, DBRepository<BackgroundJob>>();
            services.AddScoped<IPDOData<BackgroundJob>, PDOData<BackgroundJob>>();

            services.AddScoped<IDBRepository<EventStatusList>, DBRepository<EventStatusList>>();
            services.AddScoped<IPDOData<EventStatusList>, PDOData<EventStatusList>>();

            services.AddScoped<IDBRepository<EventType>, DBRepository<EventType>>();
            services.AddScoped<IPDOData<EventType>, PDOData<EventType>>();

            services.AddScoped<IDBRepository<OfferImage>, DBRepository<OfferImage>>();
            services.AddScoped<IPDOData<OfferImage>, PDOData<OfferImage>>();

            services.AddScoped<IDBRepository<MeasureStatusList>, DBRepository<MeasureStatusList>>();
            services.AddScoped<IPDOData<MeasureStatusList>, PDOData<MeasureStatusList>>();

            services.AddScoped<IDBRepository<WarehouseOrderTracking>, DBRepository<WarehouseOrderTracking>>();
            services.AddScoped<IPDOData<WarehouseOrderTracking>, PDOData<WarehouseOrderTracking>>();

            services.AddScoped<IDBRepository<TwentyFourSevenConfiguration>, DBRepository<TwentyFourSevenConfiguration>>();
            services.AddScoped<IPDOData<TwentyFourSevenConfiguration>, PDOData<TwentyFourSevenConfiguration>>();

            services.AddScoped<IDBRepository<TextTemplate>, DBRepository<TextTemplate>>();
            services.AddScoped<IPDOData<TextTemplate>, PDOData<TextTemplate>>();

            services.AddScoped<IDBRepository<InternalEquipment>, DBRepository<InternalEquipment>>();
            services.AddScoped<IPDOData<InternalEquipment>, PDOData<InternalEquipment>>();

            services.AddScoped<IDBRepository<EquipmentImage>, DBRepository<EquipmentImage>>();
            services.AddScoped<IPDOData<EquipmentImage>, PDOData<EquipmentImage>>();

            services.AddScoped<IDBRepository<EquipmentDetail>, DBRepository<EquipmentDetail>>();
            services.AddScoped<IPDOData<EquipmentDetail>, PDOData<EquipmentDetail>>();

            services.AddScoped<IDBRepository<EquipmentDetailType>, DBRepository<EquipmentDetailType>>();
            services.AddScoped<IPDOData<EquipmentDetailType>, PDOData<EquipmentDetailType>>();

            services.AddScoped<IDBRepository<AutoGenerateNumber>, DBRepository<AutoGenerateNumber>>();
            services.AddScoped<IPDOData<AutoGenerateNumber>, PDOData<AutoGenerateNumber>>();

            services.AddScoped<IDBRepository<InternalEquipmentChecklist>, DBRepository<InternalEquipmentChecklist>>();
            services.AddScoped<IPDOData<InternalEquipmentChecklist>, PDOData<InternalEquipmentChecklist>>();

            services.AddScoped<IDBRepository<HseChecklist>, DBRepository<HseChecklist>>();
            services.AddScoped<IPDOData<HseChecklist>, PDOData<HseChecklist>>();

            services.AddScoped<IDBRepository<Contact>, DBRepository<Contact>>();
            services.AddScoped<IPDOData<Contact>, PDOData<Contact>>();

            services.AddScoped<IDBRepository<ContactAddress>, DBRepository<ContactAddress>>();
            services.AddScoped<IPDOData<ContactAddress>, PDOData<ContactAddress>>();

            services.AddScoped<IDBRepository<CustomerAddress>, DBRepository<CustomerAddress>>();
            services.AddScoped<IPDOData<CustomerAddress>, PDOData<CustomerAddress>>();

            services.AddScoped<IDBRepository<LeadAddress>, DBRepository<LeadAddress>>();
            services.AddScoped<IPDOData<LeadAddress>, PDOData<LeadAddress>>();

            services.AddScoped<IDBRepository<City>, DBRepository<City>>();
            services.AddScoped<IPDOData<City>, PDOData<City>>();

            services.AddScoped<IDBRepository<EquipmentCategory>, DBRepository<EquipmentCategory>>();
            services.AddScoped<IPDOData<EquipmentCategory>, PDOData<EquipmentCategory>>();

            services.AddScoped<IDBRepository<EquipmentOwnStatusList>, DBRepository<EquipmentOwnStatusList>>();
            services.AddScoped<IPDOData<EquipmentOwnStatusList>, PDOData<EquipmentOwnStatusList>>();

            services.AddScoped<IDBRepository<ListConfiguration>, DBRepository<ListConfiguration>>();
            services.AddScoped<IPDOData<ListConfiguration>, PDOData<ListConfiguration>>();

            services.AddScoped<IDBRepository<SmsSetting>, DBRepository<SmsSetting>>();
            services.AddScoped<IPDOData<SmsSetting>, PDOData<SmsSetting>>();

            services.AddScoped<IDBRepository<Customer>, DBRepository<Customer>>();
            services.AddScoped<IPDOData<Customer>, PDOData<Customer>>();

            services.AddScoped<IDBRepository<UniMicroConfiguration>, DBRepository<UniMicroConfiguration>>();
            services.AddScoped<IPDOData<UniMicroConfiguration>, PDOData<UniMicroConfiguration>>();

            services.AddScoped<IDBRepository<HourAddition>, DBRepository<HourAddition>>();
            services.AddScoped<IPDOData<HourAddition>, PDOData<HourAddition>>();

            services.AddScoped<IDBRepository<FikenConfiguration>, DBRepository<FikenConfiguration>>();
            services.AddScoped<IPDOData<FikenConfiguration>, PDOData<FikenConfiguration>>();

            services.AddScoped<IDBRepository<Customer>, DBRepository<Customer>>();
            services.AddScoped<IPDOData<Customer>, PDOData<Customer>>();

            services.AddScoped<IDBRepository<ChemicalList>, DBRepository<ChemicalList>>();
            services.AddScoped<IPDOData<ChemicalList>, PDOData<ChemicalList>>();

            services.AddScoped<IDBRepository<CustomerIndustry>, DBRepository<CustomerIndustry>>();
            services.AddScoped<IPDOData<CustomerIndustry>, PDOData<CustomerIndustry>>();

            services.AddScoped<IDBRepository<CustomerPriority>, DBRepository<CustomerPriority>>();
            services.AddScoped<IPDOData<CustomerPriority>, PDOData<CustomerPriority>>();

            services.AddScoped<IDBRepository<CustomerShipment>, DBRepository<CustomerShipment>>();
            services.AddScoped<IPDOData<CustomerShipment>, PDOData<CustomerShipment>>();

            services.AddScoped<IDBRepository<Customer>, DBRepository<Customer>>();
            services.AddScoped<IPDOData<Customer>, PDOData<Customer>>();

            services.AddScoped<IDBRepository<Expertise>, DBRepository<Expertise>>();
            services.AddScoped<IPDOData<Expertise>, PDOData<Expertise>>();

            services.AddScoped<IDBRepository<ExpertiseProgress>, DBRepository<ExpertiseProgress>>();
            services.AddScoped<IPDOData<ExpertiseProgress>, PDOData<ExpertiseProgress>>();

            services.AddScoped<IDBRepository<ExpertiseSubtype>, DBRepository<ExpertiseSubtype>>();
            services.AddScoped<IPDOData<ExpertiseSubtype>, PDOData<ExpertiseSubtype>>();

            services.AddScoped<IDBRepository<Equipment>, DBRepository<Equipment>>();
            services.AddScoped<IPDOData<Equipment>, PDOData<Equipment>>();

            services.AddScoped<IDBRepository<Inspection>, DBRepository<Inspection>>();
            services.AddScoped<IPDOData<Inspection>, PDOData<Inspection>>();

            services.AddScoped<IDBRepository<InspectionHistory>, DBRepository<InspectionHistory>>();
            services.AddScoped<IPDOData<InspectionHistory>, PDOData<InspectionHistory>>();

            services.AddScoped<IDBRepository<Building>, DBRepository<Building>>();
            services.AddScoped<IPDOData<Building>, PDOData<Building>>();

            services.AddScoped<IDBRepository<Hour>, DBRepository<Hour>>();
            services.AddScoped<IPDOData<Hour>, PDOData<Hour>>();

            services.AddScoped<IDBRepository<WorkType>, DBRepository<WorkType>>();
            services.AddScoped<IPDOData<WorkType>, PDOData<WorkType>>();

            services.AddScoped<IDBRepository<Order>, DBRepository<Order>>();
            services.AddScoped<IPDOData<Order>, PDOData<Order>>();

            services.AddScoped<IDBRepository<User>, DBRepository<User>>();
            services.AddScoped<IPDOData<User>, PDOData<User>>();

            services.AddScoped<IDBRepository<UserIntegrationReference>, DBRepository<UserIntegrationReference>>();
            services.AddScoped<IPDOData<UserIntegrationReference>, PDOData<UserIntegrationReference>>();

            services.AddScoped<IDBRepository<UserAccess>, DBRepository<UserAccess>>();
            services.AddScoped<IPDOData<UserAccess>, PDOData<UserAccess>>();

            services.AddScoped<IDBRepository<WebPage>, DBRepository<WebPage>>();
            services.AddScoped<IPDOData<WebPage>, PDOData<WebPage>>();

            services.AddScoped<IDBRepository<UserRole>, DBRepository<UserRole>>();
            services.AddScoped<IPDOData<UserRole>, PDOData<UserRole>>();

            services.AddScoped<IDBRepository<Department>, DBRepository<Department>>();
            services.AddScoped<IPDOData<Department>, PDOData<Department>>();

            services.AddScoped<IDBRepository<Product>, DBRepository<Product>>();
            services.AddScoped<IPDOData<Product>, PDOData<Product>>();

            services.AddScoped<IDBRepository<ProductAttachment>, DBRepository<ProductAttachment>>();
            services.AddScoped<IPDOData<ProductAttachment>, PDOData<ProductAttachment>>();

            services.AddScoped<IDBRepository<ProductGroup>, DBRepository<ProductGroup>>();
            services.AddScoped<IPDOData<ProductGroup>, PDOData<ProductGroup>>();

            services.AddScoped<IDBRepository<ProductTax>, DBRepository<ProductTax>>();
            services.AddScoped<IPDOData<ProductTax>, PDOData<ProductTax>>();

            services.AddScoped<IDBRepository<ProductType>, DBRepository<ProductType>>();
            services.AddScoped<IPDOData<ProductType>, PDOData<ProductType>>();

            services.AddScoped<IDBRepository<ProductEarningGroup>, DBRepository<ProductEarningGroup>>();
            services.AddScoped<IPDOData<ProductEarningGroup>, PDOData<ProductEarningGroup>>();

            services.AddScoped<IDBRepository<ProductUnit>, DBRepository<ProductUnit>>();
            services.AddScoped<IPDOData<ProductUnit>, PDOData<ProductUnit>>();

            services.AddScoped<IDBRepository<ProductDiscount>, DBRepository<ProductDiscount>>();
            services.AddScoped<IPDOData<ProductDiscount>, PDOData<ProductDiscount>>();

            services.AddScoped<IDBRepository<AbsenceType>, DBRepository<AbsenceType>>();
            services.AddScoped<IPDOData<AbsenceType>, PDOData<AbsenceType>>();

            services.AddScoped<IDBRepository<MonthLock>, DBRepository<MonthLock>>();
            services.AddScoped<IPDOData<MonthLock>, PDOData<MonthLock>>();

            services.AddScoped<IDBRepository<DayLock>, DBRepository<DayLock>>();
            services.AddScoped<IPDOData<DayLock>, PDOData<DayLock>>();

            services.AddScoped<IDBRepository<OrderProduct>, DBRepository<OrderProduct>>();
            services.AddScoped<IPDOData<OrderProduct>, PDOData<OrderProduct>>();

            //services.AddScoped<IDBRepository<OrderStatusNotification>, DBRepository<OrderStatusNotification>>();
            //services.AddScoped<IPDOData<OrderStatusNotification>, PDOData<OrderStatusNotification>>();

            services.AddScoped<IDBRepository<ProductPriceList>, DBRepository<ProductPriceList>>();
            services.AddScoped<IPDOData<ProductPriceList>, PDOData<ProductPriceList>>();

            services.AddScoped<IDBRepository<Project>, DBRepository<Project>>();
            services.AddScoped<IPDOData<Project>, PDOData<Project>>();

            services.AddScoped<IDBRepository<CheckList>, DBRepository<CheckList>>();
            services.AddScoped<IPDOData<CheckList>, PDOData<CheckList>>();

            services.AddScoped<IDBRepository<ChecklistPeriod>, DBRepository<ChecklistPeriod>>();
            services.AddScoped<IPDOData<ChecklistPeriod>, PDOData<ChecklistPeriod>>();

            services.AddScoped<IDBRepository<ChecklistCategory>, DBRepository<ChecklistCategory>>();
            services.AddScoped<IPDOData<ChecklistCategory>, PDOData<ChecklistCategory>>();

            services.AddScoped<IDBRepository<OrderChecklist>, DBRepository<OrderChecklist>>();
            services.AddScoped<IPDOData<OrderChecklist>, PDOData<OrderChecklist>>();

            services.AddScoped<IDBRepository<EquipmentChecklist>, DBRepository<EquipmentChecklist>>();
            services.AddScoped<IPDOData<EquipmentChecklist>, PDOData<EquipmentChecklist>>();

            services.AddScoped<IDBRepository<OfferChecklist>, DBRepository<OfferChecklist>>();
            services.AddScoped<IPDOData<OfferChecklist>, PDOData<OfferChecklist>>();

            services.AddScoped<IDBRepository<InspectionChecklist>, DBRepository<InspectionChecklist>>();
            services.AddScoped<IPDOData<InspectionChecklist>, PDOData<InspectionChecklist>>();

            services.AddScoped<IDBRepository<CommonChecklist>, DBRepository<CommonChecklist>>();
            services.AddScoped<IPDOData<CommonChecklist>, PDOData<CommonChecklist>>();

            services.AddScoped<IDBRepository<EquipmentType>, DBRepository<EquipmentType>>();
            services.AddScoped<IPDOData<EquipmentType>, PDOData<EquipmentType>>();

            services.AddScoped<IDBRepository<EquipmentPart>, DBRepository<EquipmentPart>>();
            services.AddScoped<IPDOData<EquipmentPart>, PDOData<EquipmentPart>>();

            services.AddScoped<IDBRepository<Refrigerant>, DBRepository<Refrigerant>>();
            services.AddScoped<IPDOData<Refrigerant>, PDOData<Refrigerant>>();

            services.AddScoped<IDBRepository<BuildingContact>, DBRepository<BuildingContact>>();
            services.AddScoped<IPDOData<BuildingContact>, PDOData<BuildingContact>>();

            services.AddScoped<IDBRepository<OrderType>, DBRepository<OrderType>>();
            services.AddScoped<IPDOData<OrderType>, PDOData<OrderType>>();

            services.AddScoped<IDBRepository<InternalEquipmentUsageHistory>, DBRepository<InternalEquipmentUsageHistory>>();
            services.AddScoped<IPDOData<InternalEquipmentUsageHistory>, PDOData<InternalEquipmentUsageHistory>>();

            services.AddScoped<IDBRepository<OrderStandard>, DBRepository<OrderStandard>>();
            services.AddScoped<IPDOData<OrderStandard>, PDOData<OrderStandard>>();

            services.AddScoped<IDBRepository<ToDoStatusType>, DBRepository<ToDoStatusType>>();
            services.AddScoped<IPDOData<ToDoStatusType>, PDOData<ToDoStatusType>>();
            //OrderImage
            services.AddScoped<IDBRepository<OrderImage>, DBRepository<OrderImage>>();
            services.AddScoped<IPDOData<OrderImage>, PDOData<OrderImage>>();

            services.AddScoped<IDBRepository<ExpertiseType>, DBRepository<ExpertiseType>>();
            services.AddScoped<IPDOData<ExpertiseType>, PDOData<ExpertiseType>>();

            services.AddScoped<IDBRepository<EquipmentArea>, DBRepository<EquipmentArea>>();
            services.AddScoped<IPDOData<EquipmentArea>, PDOData<EquipmentArea>>();

            services.AddScoped<IDBRepository<Module>, DBRepository<Module>>();
            services.AddScoped<IPDOData<Module>, PDOData<Module>>();

            services.AddScoped<IDBRepository<DocumentTemplate>, DBRepository<DocumentTemplate>>();
            services.AddScoped<IPDOData<DocumentTemplate>, PDOData<DocumentTemplate>>();

            services.AddScoped<IDBRepository<OrderEquipment>, DBRepository<OrderEquipment>>();
            services.AddScoped<IPDOData<OrderEquipment>, PDOData<OrderEquipment>>();

            services.AddScoped<IDBRepository<OfferEquipment>, DBRepository<OfferEquipment>>();
            services.AddScoped<IPDOData<OfferEquipment>, PDOData<OfferEquipment>>();

            services.AddScoped<IDBRepository<OrderBuilding>, DBRepository<OrderBuilding>>();
            services.AddScoped<IPDOData<OrderBuilding>, PDOData<OrderBuilding>>();

            services.AddScoped<IDBRepository<OfferBuilding>, DBRepository<OfferBuilding>>();
            services.AddScoped<IPDOData<OfferBuilding>, PDOData<OfferBuilding>>();

            services.AddScoped<IDBRepository<ProductPriceHistory>, DBRepository<ProductPriceHistory>>();
            services.AddScoped<IPDOData<ProductPriceHistory>, PDOData<ProductPriceHistory>>();

            services.AddScoped<IDBRepository<UniMicroReport>, DBRepository<UniMicroReport>>();
            services.AddScoped<IPDOData<UniMicroReport>, PDOData<UniMicroReport>>();

            services.AddScoped<IDBRepository<UniMicroReportHoursTrack>, DBRepository<UniMicroReportHoursTrack>>();
            services.AddScoped<IPDOData<UniMicroReportHoursTrack>, PDOData<UniMicroReportHoursTrack>>();

            services.AddScoped<IDBRepository<UniMicroSetting>, DBRepository<UniMicroSetting>>();
            services.AddScoped<IPDOData<UniMicroSetting>, PDOData<UniMicroSetting>>();

            services.AddScoped<IDBRepository<EquipmentModel>, DBRepository<EquipmentModel>>();
            services.AddScoped<IPDOData<EquipmentModel>, PDOData<EquipmentModel>>();

            services.AddScoped<IDBRepository<EquipmentFabricate>, DBRepository<EquipmentFabricate>>();
            services.AddScoped<IPDOData<EquipmentFabricate>, PDOData<EquipmentFabricate>>();

            services.AddScoped<IDBRepository<EquipmentStatusList>, DBRepository<EquipmentStatusList>>();
            services.AddScoped<IPDOData<EquipmentStatusList>, PDOData<EquipmentStatusList>>();

            services.AddScoped<IDBRepository<CommonSetting>, DBRepository<CommonSetting>>();
            services.AddScoped<IPDOData<CommonSetting>, PDOData<CommonSetting>>();

            services.AddScoped<IDBRepository<CordelConfiguration>, DBRepository<CordelConfiguration>>();
            services.AddScoped<IPDOData<CordelConfiguration>, PDOData<CordelConfiguration>>();

            services.AddScoped<IDBRepository<BuildingHistory>, DBRepository<BuildingHistory>>();
            services.AddScoped<IPDOData<BuildingHistory>, PDOData<BuildingHistory>>();

            services.AddScoped<IDBRepository<Invoice>, DBRepository<Invoice>>();
            services.AddScoped<IPDOData<Invoice>, PDOData<Invoice>>();

            services.AddScoped<IDBRepository<InvoiceTurnoverSummary>, DBRepository<InvoiceTurnoverSummary>>();
            services.AddScoped<IPDOData<InvoiceTurnoverSummary>, PDOData<InvoiceTurnoverSummary>>();

            services.AddScoped<IDBRepository<OfferType>, DBRepository<OfferType>>();
            services.AddScoped<IPDOData<OfferType>, PDOData<OfferType>>();

            services.AddScoped<IDBRepository<OfferStatusList>, DBRepository<OfferStatusList>>();
            services.AddScoped<IPDOData<OfferStatusList>, PDOData<OfferStatusList>>();

            services.AddScoped<IDBRepository<ExpensePaymentType>, DBRepository<ExpensePaymentType>>();
            services.AddScoped<IPDOData<ExpensePaymentType>, PDOData<ExpensePaymentType>>();

            services.AddScoped<IDBRepository<InvoiceItem>, DBRepository<InvoiceItem>>();
            services.AddScoped<IPDOData<InvoiceItem>, PDOData<InvoiceItem>>();

            services.AddScoped<IDBRepository<InvoiceHistory>, DBRepository<InvoiceHistory>>();
            services.AddScoped<IPDOData<InvoiceHistory>, PDOData<InvoiceHistory>>();

            services.AddScoped<IDBRepository<InvoiceItemHistory>, DBRepository<InvoiceItemHistory>>();
            services.AddScoped<IPDOData<InvoiceItemHistory>, PDOData<InvoiceItemHistory>>();

            services.AddScoped<IDBRepository<AirExtractAndSupply>, DBRepository<AirExtractAndSupply>>();
            services.AddScoped<IPDOData<AirExtractAndSupply>, PDOData<AirExtractAndSupply>>();

            services.AddScoped<IDBRepository<CustomerBuilding>, DBRepository<CustomerBuilding>>();
            services.AddScoped<IPDOData<CustomerBuilding>, PDOData<CustomerBuilding>>();

            services.AddScoped<IDBRepository<InvoiceAttachmentFile>, DBRepository<InvoiceAttachmentFile>>();
            services.AddScoped<IPDOData<InvoiceAttachmentFile>, PDOData<InvoiceAttachmentFile>>();

            services.AddScoped<IDBRepository<OfferAttachmentFile>, DBRepository<OfferAttachmentFile>>();
            services.AddScoped<IPDOData<OfferAttachmentFile>, PDOData<OfferAttachmentFile>>();

            services.AddScoped<IDBRepository<ModuleAttachmentFile>, DBRepository<ModuleAttachmentFile>>();
            services.AddScoped<IPDOData<ModuleAttachmentFile>, PDOData<ModuleAttachmentFile>>();

            services.AddScoped<IDBRepository<ProductOfferAttachment>, DBRepository<ProductOfferAttachment>>();
            services.AddScoped<IPDOData<ProductOfferAttachment>, PDOData<ProductOfferAttachment>>();

            services.AddScoped<IDBRepository<InvoiceSetting>, DBRepository<InvoiceSetting>>();
            services.AddScoped<IPDOData<InvoiceSetting>, PDOData<InvoiceSetting>>();

            services.AddScoped<IDBRepository<InvoiceChecklist>, DBRepository<InvoiceChecklist>>();
            services.AddScoped<IPDOData<InvoiceChecklist>, PDOData<InvoiceChecklist>>();

            services.AddScoped<IDBRepository<OrderOverview>, DBRepository<OrderOverview>>();
            services.AddScoped<IPDOData<OrderOverview>, PDOData<OrderOverview>>();

            services.AddScoped<IDBRepository<OrderParticipantStatu>, DBRepository<OrderParticipantStatu>>();
            services.AddScoped<IPDOData<OrderParticipantStatu>, PDOData<OrderParticipantStatu>>();

            services.AddScoped<IDBRepository<InvoiceActivity>, DBRepository<InvoiceActivity>>();
            services.AddScoped<IPDOData<InvoiceActivity>, PDOData<InvoiceActivity>>();

            services.AddScoped<IDBRepository<DrainFill>, DBRepository<DrainFill>>();
            services.AddScoped<IPDOData<DrainFill>, PDOData<DrainFill>>();

            services.AddScoped<IDBRepository<DrainFillHistory>, DBRepository<DrainFillHistory>>();
            services.AddScoped<IPDOData<DrainFillHistory>, PDOData<DrainFillHistory>>();

            services.AddScoped<IDBRepository<Holiday>, DBRepository<Holiday>>();
            services.AddScoped<IPDOData<Holiday>, PDOData<Holiday>>();

            services.AddScoped<IDBRepository<OrderCategory>, DBRepository<OrderCategory>>();
            services.AddScoped<IPDOData<OrderCategory>, PDOData<OrderCategory>>();

            services.AddScoped<IDBRepository<Event>, DBRepository<Event>>();
            services.AddScoped<IPDOData<Event>, PDOData<Event>>();

            services.AddScoped<IDBRepository<EventNotificationSetting>, DBRepository<EventNotificationSetting>>();
            services.AddScoped<IPDOData<EventNotificationSetting>, PDOData<EventNotificationSetting>>();

            services.AddScoped<IDBRepository<EventCategory>, DBRepository<EventCategory>>();
            services.AddScoped<IPDOData<EventCategory>, PDOData<EventCategory>>();

            services.AddScoped<IDBRepository<ChemicalListCategory>, DBRepository<ChemicalListCategory>>();
            services.AddScoped<IPDOData<ChemicalListCategory>, PDOData<ChemicalListCategory>>();

            services.AddScoped<IDBRepository<ChemicalListRisk>, DBRepository<ChemicalListRisk>>();
            services.AddScoped<IPDOData<ChemicalListRisk>, PDOData<ChemicalListRisk>>();

            services.AddScoped<IDBRepository<ChemicalListDanger>, DBRepository<ChemicalListDanger>>();
            services.AddScoped<IPDOData<ChemicalListDanger>, PDOData<ChemicalListDanger>>();

            services.AddScoped<IDBRepository<EventLocation>, DBRepository<EventLocation>>();
            services.AddScoped<IPDOData<EventLocation>, PDOData<EventLocation>>();

            services.AddScoped<IDBRepository<NotificationTemplate>, DBRepository<NotificationTemplate>>();
            services.AddScoped<IPDOData<NotificationTemplate>, PDOData<NotificationTemplate>>();

            services.AddScoped<IDBRepository<ToDo>, DBRepository<ToDo>>();
            services.AddScoped<IPDOData<ToDo>, PDOData<ToDo>>();

            services.AddScoped<IDBRepository<TripletexSetting>, DBRepository<TripletexSetting>>();
            services.AddScoped<IPDOData<TripletexSetting>, PDOData<TripletexSetting>>();

            services.AddScoped<IDBRepository<TripletexLedgerAccount>, DBRepository<TripletexLedgerAccount>>();
            services.AddScoped<IPDOData<TripletexLedgerAccount>, PDOData<TripletexLedgerAccount>>();

            services.AddScoped<IDBRepository<TripletexVatType>, DBRepository<TripletexVatType>>();
            services.AddScoped<IPDOData<TripletexVatType>, PDOData<TripletexVatType>>();

            services.AddScoped<IDBRepository<EnabledIntegration>, DBRepository<EnabledIntegration>>();
            services.AddScoped<IPDOData<EnabledIntegration>, PDOData<EnabledIntegration>>();

            services.AddScoped<IDBRepository<PowerOfficeConfiguration>, DBRepository<PowerOfficeConfiguration>>();
            services.AddScoped<IPDOData<PowerOfficeConfiguration>, PDOData<PowerOfficeConfiguration>>();

            services.AddScoped<IDBRepository<CoBuilderConfiguration>, DBRepository<CoBuilderConfiguration>>();
            services.AddScoped<IPDOData<CoBuilderConfiguration>, PDOData<CoBuilderConfiguration>>();

            services.AddScoped<IDBRepository<EhfConfiguration>, DBRepository<EhfConfiguration>>();
            services.AddScoped<IPDOData<EhfConfiguration>, PDOData<EhfConfiguration>>();

            services.AddScoped<IDBRepository<SystemConfiguration>, DBRepository<SystemConfiguration>>();
            services.AddScoped<IPDOData<SystemConfiguration>, PDOData<SystemConfiguration>>();

            services.AddScoped<IDBRepository<SystemConfiguration_V2>, DBRepository<SystemConfiguration_V2>>();
            services.AddScoped<IPDOData<SystemConfiguration_V2>, PDOData<SystemConfiguration_V2>>();

            services.AddScoped<IDBRepository<SystemCustomization>, DBRepository<SystemCustomization>>();
            services.AddScoped<IPDOData<SystemCustomization>, PDOData<SystemCustomization>>();

            //NotificationsQueueEmail & HostedService services
            services.AddScoped<IDBRepository<NotificationsQueueEmail>, DBRepository<NotificationsQueueEmail>>();
            services.AddScoped<IPDOData<NotificationsQueueEmail>, PDOData<NotificationsQueueEmail>>();
            //Offer
            services.AddScoped<IDBRepository<Offer>, DBRepository<Offer>>();
            services.AddScoped<IPDOData<Offer>, PDOData<Offer>>();

            services.AddScoped<IDBRepository<OfferOrderOverview>, DBRepository<OfferOrderOverview>>();
            services.AddScoped<IPDOData<OfferOrderOverview>, PDOData<OfferOrderOverview>>();

            services.AddScoped<IDBRepository<OfferProduct>, DBRepository<OfferProduct>>();
            services.AddScoped<IPDOData<OfferProduct>, PDOData<OfferProduct>>();

            services.AddScoped<IDBRepository<ResourcePlanning>, DBRepository<ResourcePlanning>>();
            services.AddScoped<IPDOData<ResourcePlanning>, PDOData<ResourcePlanning>>();

            services.AddScoped<IDBRepository<OrderPlan>, DBRepository<OrderPlan>>();
            services.AddScoped<IPDOData<OrderPlan>, PDOData<OrderPlan>>();

            services.AddScoped<IDBRepository<ChecklistDefault>, DBRepository<ChecklistDefault>>();
            services.AddScoped<IPDOData<ChecklistDefault>, PDOData<ChecklistDefault>>();

            services.AddScoped<IDBRepository<Permission>, DBRepository<Permission>>();
            services.AddScoped<IPDOData<Permission>, PDOData<Permission>>();

            services.AddScoped<IDBRepository<EquipmentProduct>, DBRepository<EquipmentProduct>>();
            services.AddScoped<IPDOData<EquipmentProduct>, PDOData<EquipmentProduct>>();

            services.AddScoped<IDBRepository<TripletexSupplierInvoice>, DBRepository<TripletexSupplierInvoice>>();
            services.AddScoped<IPDOData<TripletexSupplierInvoice>, PDOData<TripletexSupplierInvoice>>();

            services.AddScoped<IDBRepository<OrderStatusList>, DBRepository<OrderStatusList>>();
            services.AddScoped<IPDOData<OrderStatusList>, PDOData<OrderStatusList>>();

            services.AddScoped<IDBRepository<AzureFolderItem>, DBRepository<AzureFolderItem>>();
            services.AddScoped<IPDOData<AzureFolderItem>, PDOData<AzureFolderItem>>();

            services.AddScoped<IDBRepository<AzureStorageSetting>, DBRepository<AzureStorageSetting>>();
            services.AddScoped<IPDOData<AzureStorageSetting>, PDOData<AzureStorageSetting>>();

            services.AddScoped<IDBRepository<Wiki>, DBRepository<Wiki>>();
            services.AddScoped<IPDOData<Wiki>, PDOData<Wiki>>();

            services.AddScoped<IDBRepository<VismaConfiguration>, DBRepository<VismaConfiguration>>();
            services.AddScoped<IPDOData<VismaConfiguration>, PDOData<VismaConfiguration>>();

            services.AddScoped<IDBRepository<DuettConfiguration>, DBRepository<DuettConfiguration>>();
            services.AddScoped<IPDOData<DuettConfiguration>, PDOData<DuettConfiguration>>();

            services.AddScoped<IDBRepository<PackingList>, DBRepository<PackingList>>();
            services.AddScoped<IPDOData<PackingList>, PDOData<PackingList>>();

            services.AddScoped<IDBRepository<PackingListItem>, DBRepository<PackingListItem>>();
            services.AddScoped<IPDOData<PackingListItem>, PDOData<PackingListItem>>();

            services.AddScoped<IDBRepository<BuildingAddress>, DBRepository<BuildingAddress>>();
            services.AddScoped<IPDOData<BuildingAddress>, PDOData<BuildingAddress>>();

            services.AddScoped<IDBRepository<DeviationMeasure>, DBRepository<DeviationMeasure>>();
            services.AddScoped<IPDOData<DeviationMeasure>, PDOData<DeviationMeasure>>();

            services.AddScoped<IDBRepository<DocumentReport>, DBRepository<DocumentReport>>();
            services.AddScoped<IPDOData<DocumentReport>, PDOData<DocumentReport>>();

            services.AddScoped<IDBRepository<SensorData>, DBRepository<SensorData>>();
            services.AddScoped<IPDOData<SensorData>, PDOData<SensorData>>();

            services.AddScoped<IDBRepository<Bin>, DBRepository<Bin>>();
            services.AddScoped<IPDOData<Bin>, PDOData<Bin>>();

            services.AddScoped<IDBRepository<SmsSentTrack>, DBRepository<SmsSentTrack>>();
            services.AddScoped<IPDOData<SmsSentTrack>, PDOData<SmsSentTrack>>();

            services.AddScoped<IDBRepository<DefaultTermAndContent>, DBRepository<DefaultTermAndContent>>();
            services.AddScoped<IPDOData<DefaultTermAndContent>, PDOData<DefaultTermAndContent>>();

            services.AddScoped<IDBRepository<DefaultMailContent>, DBRepository<DefaultMailContent>>();
            services.AddScoped<IPDOData<DefaultMailContent>, PDOData<DefaultMailContent>>();

            services.AddScoped<IDBRepository<DefaultMailContentTranslation>, DBRepository<DefaultMailContentTranslation>>();
            services.AddScoped<IPDOData<DefaultMailContentTranslation>, PDOData<DefaultMailContentTranslation>>();

            services.AddScoped<IDBRepository<DefaultSmsContent>, DBRepository<DefaultSmsContent>>();
            services.AddScoped<IPDOData<DefaultSmsContent>, PDOData<DefaultSmsContent>>();

            services.AddScoped<IDBRepository<OrderHistory>, DBRepository<OrderHistory>>();
            services.AddScoped<IPDOData<OrderHistory>, PDOData<OrderHistory>>();

            services.AddScoped<IDBRepository<OfferHistory>, DBRepository<OfferHistory>>();
            services.AddScoped<IPDOData<OfferHistory>, PDOData<OfferHistory>>();

            services.AddScoped<IDBRepository<Notification>, DBRepository<Notification>>();
            services.AddScoped<IPDOData<Notification>, PDOData<Notification>>();

            services.AddScoped<IDBRepository<WarehouseLocationGroup>, DBRepository<WarehouseLocationGroup>>();
            services.AddScoped<IPDOData<WarehouseLocationGroup>, PDOData<WarehouseLocationGroup>>();

            services.AddScoped<IDBRepository<EquipmentHistory>, DBRepository<EquipmentHistory>>();
            services.AddScoped<IPDOData<EquipmentHistory>, PDOData<EquipmentHistory>>();

            services.AddScoped<IDBRepository<CustomerEearningAndDiscount>, DBRepository<CustomerEearningAndDiscount>>();
            services.AddScoped<IPDOData<CustomerEearningAndDiscount>, PDOData<CustomerEearningAndDiscount>>();

            services.AddScoped<IDBRepository<ProjectEarningAndDiscount>, DBRepository<ProjectEarningAndDiscount>>();
            services.AddScoped<IPDOData<ProjectEarningAndDiscount>, PDOData<ProjectEarningAndDiscount>>();

            services.AddScoped<IDBRepository<OrderEearningAndDiscount>, DBRepository<OrderEearningAndDiscount>>();
            services.AddScoped<IPDOData<OrderEearningAndDiscount>, PDOData<OrderEearningAndDiscount>>();

            services.AddScoped<IDBRepository<OfferEarningAndDiscount>, DBRepository<OfferEarningAndDiscount>>();
            services.AddScoped<IPDOData<OfferEarningAndDiscount>, PDOData<OfferEarningAndDiscount>>();

            services.AddScoped<IDBRepository<BuildingEarningAndDiscount>, DBRepository<BuildingEarningAndDiscount>>();
            services.AddScoped<IPDOData<BuildingEarningAndDiscount>, PDOData<BuildingEarningAndDiscount>>();

            services.AddScoped<IDBRepository<CustomerSaleType>, DBRepository<CustomerSaleType>>();
            services.AddScoped<IPDOData<CustomerSaleType>, PDOData<CustomerSaleType>>();

            services.AddScoped<IDBRepository<CustomerCustomField>, DBRepository<CustomerCustomField>>();
            services.AddScoped<IPDOData<CustomerCustomField>, PDOData<CustomerCustomField>>();

            services.AddScoped<IDBRepository<ClickSendConfiguration>, DBRepository<ClickSendConfiguration>>();
            services.AddScoped<IPDOData<ClickSendConfiguration>, PDOData<ClickSendConfiguration>>();

            services.AddScoped<IDBRepository<Expense>, DBRepository<Expense>>();
            services.AddScoped<IPDOData<Expense>, PDOData<Expense>>();

            services.AddScoped<IDBRepository<ExpenseItem>, DBRepository<ExpenseItem>>();
            services.AddScoped<IPDOData<ExpenseItem>, PDOData<ExpenseItem>>();

            services.AddScoped<IDBRepository<ExpenseHistory>, DBRepository<ExpenseHistory>>();
            services.AddScoped<IPDOData<ExpenseHistory>, PDOData<ExpenseHistory>>();

            services.AddScoped<IDBRepository<ProductCategory>, DBRepository<ProductCategory>>();
            services.AddScoped<IPDOData<ProductCategory>, PDOData<ProductCategory>>();

            services.AddScoped<IDBRepository<ShopboxConfiguration>, DBRepository<ShopboxConfiguration>>();
            services.AddScoped<IPDOData<ShopboxConfiguration>, PDOData<ShopboxConfiguration>>();

            services.AddScoped<IDBRepository<OpencartConfiguration>, DBRepository<OpencartConfiguration>>();
            services.AddScoped<IPDOData<OpencartConfiguration>, PDOData<OpencartConfiguration>>();

            services.AddScoped<IDBRepository<ShopboxBasket>, DBRepository<ShopboxBasket>>();
            services.AddScoped<IPDOData<ShopboxBasket>, PDOData<ShopboxBasket>>();

            services.AddScoped<IDBRepository<ShopboxBasketItem>, DBRepository<ShopboxBasketItem>>();
            services.AddScoped<IPDOData<ShopboxBasketItem>, PDOData<ShopboxBasketItem>>();

            services.AddScoped<IDBRepository<OpencartSaleOrder>, DBRepository<OpencartSaleOrder>>();
            services.AddScoped<IPDOData<OpencartSaleOrder>, PDOData<OpencartSaleOrder>>();

            services.AddScoped<IDBRepository<OpencartSaleOrderItem>, DBRepository<OpencartSaleOrderItem>>();
            services.AddScoped<IPDOData<OpencartSaleOrderItem>, PDOData<OpencartSaleOrderItem>>();

            services.AddScoped<IDBRepository<OrderPriceRequest>, DBRepository<OrderPriceRequest>>();
            services.AddScoped<IPDOData<OrderPriceRequest>, PDOData<OrderPriceRequest>>();

            services.AddScoped<IDBRepository<Budget>, DBRepository<Budget>>();
            services.AddScoped<IPDOData<Budget>, PDOData<Budget>>();

            services.AddScoped<IDBRepository<RentalType>, DBRepository<RentalType>>();
            services.AddScoped<IPDOData<RentalType>, PDOData<RentalType>>();

            services.AddScoped<IDBRepository<PricePeriodForRental>, DBRepository<PricePeriodForRental>>();
            services.AddScoped<IPDOData<PricePeriodForRental>, PDOData<PricePeriodForRental>>();

            services.AddScoped<IDBRepository<OrderRentalEquipment>, DBRepository<OrderRentalEquipment>>();
            services.AddScoped<IPDOData<OrderRentalEquipment>, PDOData<OrderRentalEquipment>>();

            services.AddScoped<IDBRepository<OrderRentalEquipmentProduct>, DBRepository<OrderRentalEquipmentProduct>>();
            services.AddScoped<IPDOData<OrderRentalEquipmentProduct>, PDOData<OrderRentalEquipmentProduct>>();

            #region warehouse_related

            services.AddScoped<IDBRepository<Stock>, DBRepository<Stock>>();
            services.AddScoped<IPDOData<Stock>, PDOData<Stock>>();

            services.AddScoped<IDBRepository<WarehouseOrderSegment>, DBRepository<WarehouseOrderSegment>>();
            services.AddScoped<IPDOData<WarehouseOrderSegment>, PDOData<WarehouseOrderSegment>>();

            services.AddScoped<IDBRepository<WarehouseOrderType>, DBRepository<WarehouseOrderType>>();
            services.AddScoped<IPDOData<WarehouseOrderType>, PDOData<WarehouseOrderType>>();

            services.AddScoped<IDBRepository<Warehouse>, DBRepository<Warehouse>>();
            services.AddScoped<IPDOData<Warehouse>, PDOData<Warehouse>>();

            services.AddScoped<IDBRepository<WarehouseLocation>, DBRepository<WarehouseLocation>>();
            services.AddScoped<IPDOData<WarehouseLocation>, PDOData<WarehouseLocation>>();

            services.AddScoped<IDBRepository<WarehouseAdjustOrder>, DBRepository<WarehouseAdjustOrder>>();
            services.AddScoped<IPDOData<WarehouseAdjustOrder>, PDOData<WarehouseAdjustOrder>>();

            services.AddScoped<IDBRepository<WarehouseOrder>, DBRepository<WarehouseOrder>>();
            services.AddScoped<IPDOData<WarehouseOrder>, PDOData<WarehouseOrder>>();

            services.AddScoped<IDBRepository<WarehouseOrderAttachment>, DBRepository<WarehouseOrderAttachment>>();
            services.AddScoped<IPDOData<WarehouseOrderAttachment>, PDOData<WarehouseOrderAttachment>>();

            services.AddScoped<IDBRepository<WarehouseOrderItem>, DBRepository<WarehouseOrderItem>>();
            services.AddScoped<IPDOData<WarehouseOrderItem>, PDOData<WarehouseOrderItem>>();

            services.AddScoped<IDBRepository<WarehousePurchaseOrder>, DBRepository<WarehousePurchaseOrder>>();
            services.AddScoped<IPDOData<WarehousePurchaseOrder>, PDOData<WarehousePurchaseOrder>>();

            services.AddScoped<IDBRepository<WarehouseReceivedOrder>, DBRepository<WarehouseReceivedOrder>>();
            services.AddScoped<IPDOData<WarehouseReceivedOrder>, PDOData<WarehouseReceivedOrder>>();

            services.AddScoped<IDBRepository<WarehouseReceivedOrder>, DBRepository<WarehouseReceivedOrder>>();
            services.AddScoped<IPDOData<WarehouseReceivedOrder>, PDOData<WarehouseReceivedOrder>>();

            services.AddScoped<IDBRepository<CCSheet>, DBRepository<CCSheet>>();
            services.AddScoped<IPDOData<CCSheet>, PDOData<CCSheet>>();

            services.AddScoped<IDBRepository<CCSheetItem>, DBRepository<CCSheetItem>>();
            services.AddScoped<IPDOData<CCSheetItem>, PDOData<CCSheetItem>>();

            services.AddScoped<IDBRepository<UnitMatrix>, DBRepository<UnitMatrix>>();
            services.AddScoped<IPDOData<UnitMatrix>, PDOData<UnitMatrix>>();

            services.AddScoped<IDBRepository<ProductBatchNumber>, DBRepository<ProductBatchNumber>>();
            services.AddScoped<IPDOData<ProductBatchNumber>, PDOData<ProductBatchNumber>>();

            services.AddScoped<IDBRepository<ProductStockHistory>, DBRepository<ProductStockHistory>>();
            services.AddScoped<IPDOData<ProductStockHistory>, PDOData<ProductStockHistory>>();

            services.AddScoped<IDBRepository<ProductStockTracking>, DBRepository<ProductStockTracking>>();
            services.AddScoped<IPDOData<ProductStockTracking>, PDOData<ProductStockTracking>>();

            services.AddScoped<IDBRepository<ProductPriceImport>, DBRepository<ProductPriceImport>>();
            services.AddScoped<IPDOData<ProductPriceImport>, PDOData<ProductPriceImport>>();

            services.AddScoped<IDBRepository<ProductPackage>, DBRepository<ProductPackage>>();
            services.AddScoped<IPDOData<ProductPackage>, PDOData<ProductPackage>>();

            services.AddScoped<IDBRepository<Currency>, DBRepository<Currency>>();
            services.AddScoped<IPDOData<Currency>, PDOData<Currency>>();

            services.AddScoped<IDBRepository<CurrencyList>, DBRepository<CurrencyList>>();
            services.AddScoped<IPDOData<CurrencyList>, PDOData<CurrencyList>>();

            services.AddScoped<IDBRepository<CurrencyRateHistory>, DBRepository<CurrencyRateHistory>>();
            services.AddScoped<IPDOData<CurrencyRateHistory>, PDOData<CurrencyRateHistory>>();

            services.AddScoped<IDBRepository<CustomerNetPrice>, DBRepository<CustomerNetPrice>>();
            services.AddScoped<IPDOData<CustomerNetPrice>, PDOData<CustomerNetPrice>>();

            services.AddScoped<IDBRepository<DiscountGroup>, DBRepository<DiscountGroup>>();
            services.AddScoped<IPDOData<DiscountGroup>, PDOData<DiscountGroup>>();

            services.AddScoped<IDBRepository<HourWorktypeDiscountEarning>, DBRepository<HourWorktypeDiscountEarning>>();
            services.AddScoped<IPDOData<HourWorktypeDiscountEarning>, PDOData<HourWorktypeDiscountEarning>>();

            services.AddScoped<IDBRepository<GrossMargin>, DBRepository<GrossMargin>>();
            services.AddScoped<IPDOData<GrossMargin>, PDOData<GrossMargin>>();

            services.AddScoped<IDBRepository<ProductSupplier>, DBRepository<ProductSupplier>>();
            services.AddScoped<IPDOData<ProductSupplier>, PDOData<ProductSupplier>>();

            services.AddScoped<IDBRepository<SalesAccount>, DBRepository<SalesAccount>>();
            services.AddScoped<IPDOData<SalesAccount>, PDOData<SalesAccount>>();

            services.AddScoped<IDBRepository<TransportationCost>, DBRepository<TransportationCost>>();
            services.AddScoped<IPDOData<TransportationCost>, PDOData<TransportationCost>>();

            services.AddScoped<IDBRepository<OrderMaterialStockPickTrack>, DBRepository<OrderMaterialStockPickTrack>>();
            services.AddScoped<IPDOData<OrderMaterialStockPickTrack>, PDOData<OrderMaterialStockPickTrack>>();

            services.AddScoped<IDBRepository<ProductWarehouseLocation>, DBRepository<ProductWarehouseLocation>>();
            services.AddScoped<IPDOData<ProductWarehouseLocation>, PDOData<ProductWarehouseLocation>>();
            #endregion warehouse_related

            services.AddScoped<IDBRepository<ProductSetting>, DBRepository<ProductSetting>>();
            services.AddScoped<IPDOData<ProductSetting>, PDOData<ProductSetting>>();

            services.AddScoped<IDBRepository<RentalPauseAndResume>, DBRepository<RentalPauseAndResume>>();
            services.AddScoped<IPDOData<RentalPauseAndResume>, PDOData<RentalPauseAndResume>>();

            services.AddScoped<IDBRepository<OrderRentalApproval>, DBRepository<OrderRentalApproval>>();
            services.AddScoped<IPDOData<OrderRentalApproval>, PDOData<OrderRentalApproval>>();

            services.AddScoped<IDBRepository<WorkflowState>, DBRepository<WorkflowState>>();
            services.AddScoped<IPDOData<WorkflowState>, PDOData<WorkflowState>>();

            services.AddScoped<IDBRepository<ProductWorkFlow>, DBRepository<ProductWorkFlow>>();
            services.AddScoped<IPDOData<ProductWorkFlow>, PDOData<ProductWorkFlow>>();

            services.AddScoped<IDBRepository<CalendarMeetingState>, DBRepository<CalendarMeetingState>>();
            services.AddScoped<IPDOData<CalendarMeetingState>, PDOData<CalendarMeetingState>>();

            services.AddScoped<IDBRepository<CalendarMeetingType>, DBRepository<CalendarMeetingType>>();
            services.AddScoped<IPDOData<CalendarMeetingType>, PDOData<CalendarMeetingType>>();

            services.AddScoped<IDBRepository<ProductionOrder>, DBRepository<ProductionOrder>>();
            services.AddScoped<IPDOData<ProductionOrder>, PDOData<ProductionOrder>>();

            services.AddScoped<IDBRepository<ProductionOrderItem>, DBRepository<ProductionOrderItem>>();
            services.AddScoped<IPDOData<ProductionOrderItem>, PDOData<ProductionOrderItem>>();

            services.AddScoped<IDBRepository<ProductionOrderItemHistory>, DBRepository<ProductionOrderItemHistory>>();
            services.AddScoped<IPDOData<ProductionOrderItemHistory>, PDOData<ProductionOrderItemHistory>>();

            services.AddScoped<IDBRepository<ProductionProduct>, DBRepository<ProductionProduct>>();
            services.AddScoped<IPDOData<ProductionProduct>, PDOData<ProductionProduct>>();

            services.AddScoped<IDBRepository<ReturnForm>, DBRepository<ReturnForm>>();
            services.AddScoped<IPDOData<ReturnForm>, PDOData<ReturnForm>>();

            services.AddScoped<IDBRepository<ReturnProduction>, DBRepository<ReturnProduction>>();
            services.AddScoped<IPDOData<ReturnProduction>, PDOData<ReturnProduction>>();

            services.AddScoped<IDBRepository<ReturnProductionHistory>, DBRepository<ReturnProductionHistory>>();
            services.AddScoped<IPDOData<ReturnProductionHistory>, PDOData<ReturnProductionHistory>>();

            services.AddScoped<IDBRepository<ReturnProductionItem>, DBRepository<ReturnProductionItem>>();
            services.AddScoped<IPDOData<ReturnProductionItem>, PDOData<ReturnProductionItem>>();

            services.AddScoped<IDBRepository<WorkOrderColumn>, DBRepository<WorkOrderColumn>>();
            services.AddScoped<IPDOData<WorkOrderColumn>, PDOData<WorkOrderColumn>>();

            services.AddScoped<IDBRepository<OrderModelYear>, DBRepository<OrderModelYear>>();
            services.AddScoped<IPDOData<OrderModelYear>, PDOData<OrderModelYear>>();

            services.AddScoped<IDBRepository<ProductionStockHistory>, DBRepository<ProductionStockHistory>>();
            services.AddScoped<IPDOData<ProductionStockHistory>, PDOData<ProductionStockHistory>>();

            services.AddScoped<IDBRepository<ProductionOrderChecklist>, DBRepository<ProductionOrderChecklist>>();
            services.AddScoped<IPDOData<ProductionOrderChecklist>, PDOData<ProductionOrderChecklist>>();

            services.AddScoped<IDBRepository<Appointment>, DBRepository<Appointment>>();
            services.AddScoped<IPDOData<Appointment>, PDOData<Appointment>>();

            services.AddScoped<IDBRepository<HSEProcessDiagram>, DBRepository<HSEProcessDiagram>>();
            services.AddScoped<IPDOData<HSEProcessDiagram>, PDOData<HSEProcessDiagram>>();

            services.AddScoped<IDBRepository<Lead>, DBRepository<Lead>>();
            services.AddScoped<IPDOData<Lead>, PDOData<Lead>>();

            services.AddScoped<IDBRepository<LeadStatus>, DBRepository<LeadStatus>>();
            services.AddScoped<IPDOData<LeadStatus>, PDOData<LeadStatus>>();

            services.AddScoped<IDBRepository<LeadSecondaryStatus>, DBRepository<LeadSecondaryStatus>>();
            services.AddScoped<IPDOData<LeadSecondaryStatus>, PDOData<LeadSecondaryStatus>>();

            services.AddScoped<IDBRepository<LeadAppointmentOutcome>, DBRepository<LeadAppointmentOutcome>>();
            services.AddScoped<IPDOData<LeadAppointmentOutcome>, PDOData<LeadAppointmentOutcome>>();

            services.AddScoped<IDBRepository<Note>, DBRepository<Note>>();
            services.AddScoped<IPDOData<Note>, PDOData<Note>>();

            services.AddScoped<IDBRepository<DAL.Models.OutlookEventReference>, DBRepository<DAL.Models.OutlookEventReference>>();
            services.AddScoped<IPDOData<DAL.Models.OutlookEventReference>, PDOData<DAL.Models.OutlookEventReference>>();

            services.AddScoped<IDBRepository<OutlookSyncErrorLog>, DBRepository<OutlookSyncErrorLog>>();
            services.AddScoped<IPDOData<OutlookSyncErrorLog>, PDOData<OutlookSyncErrorLog>>();

            services.AddScoped<IDBRepository<LeadHistory>, DBRepository<LeadHistory>>();
            services.AddScoped<IPDOData<LeadHistory>, PDOData<LeadHistory>>();

            services.AddScoped<IDBRepository<LeadContact>, DBRepository<LeadContact>>();
            services.AddScoped<IPDOData<LeadContact>, PDOData<LeadContact>>();

            services.AddScoped<IDBRepository<IframeDashboard>, DBRepository<IframeDashboard>>();
            services.AddScoped<IPDOData<IframeDashboard>, PDOData<IframeDashboard>>();

            services.AddScoped<IDBRepository<SmsTemplate>, DBRepository<SmsTemplate>>();
            services.AddScoped<IPDOData<SmsTemplate>, PDOData<SmsTemplate>>();

            services.AddScoped<IDBRepository<MailTemplate>, DBRepository<MailTemplate>>();
            services.AddScoped<IPDOData<MailTemplate>, PDOData<MailTemplate>>();

            services.AddScoped<IDBRepository<MailSentHistory>, DBRepository<MailSentHistory>>();
            services.AddScoped<IPDOData<MailSentHistory>, PDOData<MailSentHistory>>();

            services.AddScoped<IDBRepository<CustomerHistory>, DBRepository<CustomerHistory>>();
            services.AddScoped<IPDOData<CustomerHistory>, PDOData<CustomerHistory>>();

            services.AddScoped<IDBRepository<DashboardChart>, DBRepository<DashboardChart>>();
            services.AddScoped<IPDOData<DashboardChart>, PDOData<DashboardChart>>();

            services.AddScoped<IDBRepository<InternalEquipmentCategory>, DBRepository<InternalEquipmentCategory>>();
            services.AddScoped<IPDOData<InternalEquipmentCategory>, PDOData<InternalEquipmentCategory>>();

            services.AddScoped<IDBRepository<InternalEquipmentType>, DBRepository<InternalEquipmentType>>();
            services.AddScoped<IPDOData<InternalEquipmentType>, PDOData<InternalEquipmentType>>();

            services.AddScoped<IDBRepository<InternalEquipmentFabricate>, DBRepository<InternalEquipmentFabricate>>();
            services.AddScoped<IPDOData<InternalEquipmentFabricate>, PDOData<InternalEquipmentFabricate>>();

            services.AddScoped<IDBRepository<InternalEquipmentModel>, DBRepository<InternalEquipmentModel>>();
            services.AddScoped<IPDOData<InternalEquipmentModel>, PDOData<InternalEquipmentModel>>();

            services.AddScoped<IDBRepository<CommonBackgroundJob>, DBRepository<CommonBackgroundJob>>();
            services.AddScoped<IPDOData<CommonBackgroundJob>, PDOData<CommonBackgroundJob>>();

            services.AddScoped<IDBRepository<ProjectStatusList>, DBRepository<ProjectStatusList>>();
            services.AddScoped<IPDOData<ProjectStatusList>, PDOData<ProjectStatusList>>();

            services.AddScoped<IDBRepository<RentalApprovalAttachment_File>, DBRepository<RentalApprovalAttachment_File>>();
            services.AddScoped<IPDOData<RentalApprovalAttachment_File>, PDOData<RentalApprovalAttachment_File>>();

            services.AddScoped<IDBRepository<UserPreference>, DBRepository<UserPreference>>();
            services.AddScoped<IPDOData<UserPreference>, PDOData<UserPreference>>();

            services.AddScoped<IDBRepository<InternalEquipmentApprovalHistory>, DBRepository<InternalEquipmentApprovalHistory>>();
            services.AddScoped<IPDOData<InternalEquipmentApprovalHistory>, PDOData<InternalEquipmentApprovalHistory>>();

            services.AddScoped<IDBRepository<CustomerCallHistory>, DBRepository<CustomerCallHistory>>();
            services.AddScoped<IPDOData<CustomerCallHistory>, PDOData<CustomerCallHistory>>();

            services.AddScoped<IDBRepository<OrderHourPricing>, DBRepository<OrderHourPricing>>();
            services.AddScoped<IPDOData<OrderHourPricing>, PDOData<OrderHourPricing>>();

            services.AddScoped<IDBRepository<OfferHourPricing>, DBRepository<OfferHourPricing>>();
            services.AddScoped<IPDOData<OfferHourPricing>, PDOData<OfferHourPricing>>();

            services.AddScoped<IDBRepository<BuildingHourPricing>, DBRepository<BuildingHourPricing>>();
            services.AddScoped<IPDOData<BuildingHourPricing>, PDOData<BuildingHourPricing>>();

            services.AddScoped<IDBRepository<AppointmentOccurrence>, DBRepository<AppointmentOccurrence>>();
            services.AddScoped<IPDOData<AppointmentOccurrence>, PDOData<AppointmentOccurrence>>();

            services.AddScoped<IDBRepository<ProductInvoiceAttachment>, DBRepository<ProductInvoiceAttachment>>();
            services.AddScoped<IPDOData<ProductInvoiceAttachment>, PDOData<ProductInvoiceAttachment>>();

            services.AddScoped<IDBRepository<RentalSetting>, DBRepository<RentalSetting>>();
            services.AddScoped<IPDOData<RentalSetting>, PDOData<RentalSetting>>();

            services.AddScoped<IDBRepository<PowerOfficeDepartmentCode>, DBRepository<PowerOfficeDepartmentCode>>();
            services.AddScoped<IPDOData<PowerOfficeDepartmentCode>, PDOData<PowerOfficeDepartmentCode>>();

            services.AddScoped<IDBRepository<EquipmentRefrigerantDetail>, DBRepository<EquipmentRefrigerantDetail>>();
            services.AddScoped<IPDOData<EquipmentRefrigerantDetail>, PDOData<EquipmentRefrigerantDetail>>();

            services.AddScoped<IDBRepository<HourCostMatrix>, DBRepository<HourCostMatrix>>();
            services.AddScoped<IPDOData<HourCostMatrix>, PDOData<HourCostMatrix>>();

            services.AddScoped<IDBRepository<FieldCustomization>, DBRepository<FieldCustomization>>();
            services.AddScoped<IPDOData<FieldCustomization>, PDOData<FieldCustomization>>();

            services.AddScoped<IDBRepository<CustomerFixedPricing>, DBRepository<CustomerFixedPricing>>();
            services.AddScoped<IPDOData<CustomerFixedPricing>, PDOData<CustomerFixedPricing>>();

            services.AddScoped<IDBRepository<ProjectFixedPricing>, DBRepository<ProjectFixedPricing>>();
            services.AddScoped<IPDOData<ProjectFixedPricing>, PDOData<ProjectFixedPricing>>();

            services.AddScoped<IDBRepository<OwnSmtpConfiguration>, DBRepository<OwnSmtpConfiguration>>();
            services.AddScoped<IPDOData<OwnSmtpConfiguration>, PDOData<OwnSmtpConfiguration>>();

            services.AddScoped<IDBRepository<CostAccount>, DBRepository<CostAccount>>();
            services.AddScoped<IPDOData<CostAccount>, PDOData<CostAccount>>();

            services.AddScoped<IDBRepository<ChecklistApiSetting>, DBRepository<ChecklistApiSetting>>();
            services.AddScoped<IPDOData<ChecklistApiSetting>, PDOData<ChecklistApiSetting>>();

            services.AddScoped<IDBRepository<SupplierOrderCostHistory>, DBRepository<SupplierOrderCostHistory>>();
            services.AddScoped<IPDOData<SupplierOrderCostHistory>, PDOData<SupplierOrderCostHistory>>();

            services.AddScoped<IDBRepository<Booking>, DBRepository<Booking>>();
            services.AddScoped<IPDOData<Booking>, PDOData<Booking>>();

            services.AddScoped<IDBRepository<BookingStatus>, DBRepository<BookingStatus>>();
            services.AddScoped<IPDOData<BookingStatus>, PDOData<BookingStatus>>();

            services.AddScoped<IDBRepository<CustomerBooking>, DBRepository<CustomerBooking>>();
            services.AddScoped<IPDOData<CustomerBooking>, PDOData<CustomerBooking>>();

            services.AddScoped<IDBRepository<ChecklistApiSetting>, DBRepository<ChecklistApiSetting>>();
            services.AddScoped<IPDOData<ChecklistApiSetting>, PDOData<ChecklistApiSetting>>();

            services.AddScoped<IDBRepository<SupplierOrderCostHistory>, DBRepository<SupplierOrderCostHistory>>();
            services.AddScoped<IPDOData<SupplierOrderCostHistory>, PDOData<SupplierOrderCostHistory>>();

            services.AddScoped<IDBRepository<SupplierInvoiceAndOrder>, DBRepository<SupplierInvoiceAndOrder>>();
            services.AddScoped<IPDOData<SupplierInvoiceAndOrder>, PDOData<SupplierInvoiceAndOrder>>();

            services.AddScoped<IDBRepository<OfferMailStatusTemplate>, DBRepository<OfferMailStatusTemplate>>();
            services.AddScoped<IPDOData<OfferMailStatusTemplate>, PDOData<OfferMailStatusTemplate>>();

            services.AddScoped<IDBRepository<Placeholder>, DBRepository<Placeholder>>();
            services.AddScoped<IPDOData<Placeholder>, PDOData<Placeholder>>();

            services.AddScoped<IDBRepository<RelatedEquipmentType>, DBRepository<RelatedEquipmentType>>();
            services.AddScoped<IPDOData<RelatedEquipmentType>, PDOData<RelatedEquipmentType>>();

            services.AddScoped<IDBRepository<RelatedEquipmentParts>, DBRepository<RelatedEquipmentParts>>();
            services.AddScoped<IPDOData<RelatedEquipmentParts>, PDOData<RelatedEquipmentParts>>();

            services.AddScoped<IDBRepository<ChecklistHeaderAndFooter>, DBRepository<ChecklistHeaderAndFooter>>();
            services.AddScoped<IPDOData<ChecklistHeaderAndFooter>, PDOData<ChecklistHeaderAndFooter>>();

            services.AddScoped<IDBRepository<ChangeLog>, DBRepository<ChangeLog>>();//no need of PDOData for this

            services.AddScoped<IDBRepository<OfferMailStatusTemplate>, DBRepository<OfferMailStatusTemplate>>();
            services.AddScoped<IPDOData<OfferMailStatusTemplate>, PDOData<OfferMailStatusTemplate>>();
       
            services.AddScoped<IDBRepository<ChecklistLeakageOrRepair>, DBRepository<ChecklistLeakageOrRepair>>();
            services.AddScoped<IPDOData<ChecklistLeakageOrRepair>, PDOData<ChecklistLeakageOrRepair>>();

            services.AddScoped<IDBRepository<InspectionControlType>, DBRepository<InspectionControlType>>();
            services.AddScoped<IPDOData<InspectionControlType>, PDOData<InspectionControlType>>();

            services.AddScoped<IDBRepository<InspectionWorkType>, DBRepository<InspectionWorkType>>();
            services.AddScoped<IPDOData<InspectionWorkType>, PDOData<InspectionWorkType>>();

            services.AddScoped<IDBRepository<EquipmentInspectionDetail>, DBRepository<EquipmentInspectionDetail>>();
            services.AddScoped<IPDOData<EquipmentInspectionDetail>, PDOData<EquipmentInspectionDetail>>();

            services.AddScoped<IDBRepository<ProductAdditionalPrice>, DBRepository<ProductAdditionalPrice>>();
            services.AddScoped<IPDOData<ProductAdditionalPrice>, PDOData<ProductAdditionalPrice>>();

            services.AddScoped<IDBRepository<TaskAssignee>, DBRepository<TaskAssignee>>();
            services.AddScoped<IPDOData<TaskAssignee>, PDOData<TaskAssignee>>();
       
            services.AddScoped<IDBRepository<StockTransaction>, DBRepository<StockTransaction>>();
            services.AddScoped<IPDOData<StockTransaction>, PDOData<StockTransaction>>();

            services.AddScoped<IDBRepository<StockSnapshot>, DBRepository<StockSnapshot>>();
            services.AddScoped<IPDOData<StockSnapshot>, PDOData<StockSnapshot>>();

            services.AddScoped<IDBRepository<TaskAssignee>, DBRepository<TaskAssignee>>();
            services.AddScoped<IPDOData<TaskAssignee>, PDOData<TaskAssignee>>();

            services.AddScoped<IDBRepository<EquipmentArea>, DBRepository<EquipmentArea>>();
            services.AddScoped<IPDOData<EquipmentArea>, PDOData<EquipmentArea>>();

            services.AddScoped<IDBRepository<Shipment>, DBRepository<Shipment>>();
            services.AddScoped<IPDOData<Shipment>, PDOData<Shipment>>();

            services.AddScoped<IDBRepository<ServiceContractType>, DBRepository<ServiceContractType>>();
            services.AddScoped<IPDOData<ServiceContractType>, PDOData<ServiceContractType>>();

            services.AddScoped<IDBRepository<ServiceContractSetting>, DBRepository<ServiceContractSetting>>();
            services.AddScoped<IPDOData<ServiceContractSetting>, PDOData<ServiceContractSetting>>();

            services.AddScoped<IDBRepository<ServiceContract>, DBRepository<ServiceContract>>();
            services.AddScoped<IPDOData<ServiceContract>, PDOData<ServiceContract>>();

            services.AddScoped<IDBRepository<ServiceContractFixedPriceAgreement>, DBRepository<ServiceContractFixedPriceAgreement>>();
            services.AddScoped<IPDOData<ServiceContractFixedPriceAgreement>, PDOData<ServiceContractFixedPriceAgreement>>();

            services.AddScoped<IDBRepository<ServiceContractEarningAndDiscount>, DBRepository<ServiceContractEarningAndDiscount>>();
            services.AddScoped<IPDOData<ServiceContractEarningAndDiscount>, PDOData<ServiceContractEarningAndDiscount>>();

            services.AddScoped<IDBRepository<ServiceContractHourPricing>, DBRepository<ServiceContractHourPricing>>();
            services.AddScoped<IPDOData<ServiceContractHourPricing>, PDOData<ServiceContractHourPricing>>();

            services.AddScoped<IDBRepository<MaterialSetting>, DBRepository<MaterialSetting>>();
            services.AddScoped<IPDOData<MaterialSetting>, PDOData<MaterialSetting>>();

            services.AddScoped<IDBRepository<Certificate>, DBRepository<Certificate>>();
            services.AddScoped<IPDOData<Certificate>, PDOData<Certificate>>();

            services.AddScoped<IDBRepository<CertificateProduct>, DBRepository<CertificateProduct>>();
            services.AddScoped<IPDOData<CertificateProduct>, PDOData<CertificateProduct>>();

            services.AddScoped<IDBRepository<CertificateNumberTrack>, DBRepository<CertificateNumberTrack>>();
            services.AddScoped<IPDOData<CertificateNumberTrack>, PDOData<CertificateNumberTrack>>();

            services.AddScoped<IDBRepository<CodeGeneratedMaterial>, DBRepository<CodeGeneratedMaterial>>();
            services.AddScoped<IPDOData<CodeGeneratedMaterial>, PDOData<CodeGeneratedMaterial>>();

            services.AddScoped<IDBRepository<PaymentMethod>, DBRepository<PaymentMethod>>();
            services.AddScoped<IPDOData<PaymentMethod>, PDOData<PaymentMethod>>();

            services.AddScoped<IDBRepository<DeliveryTerm>, DBRepository<DeliveryTerm>>();
            services.AddScoped<IPDOData<DeliveryTerm>, PDOData<DeliveryTerm>>();

            services.AddScoped<IDBRepository<PaymentMethodBankDetail>, DBRepository<PaymentMethodBankDetail>>();
            services.AddScoped<IPDOData<PaymentMethodBankDetail>, PDOData<PaymentMethodBankDetail>>();

            services.AddScoped<IDBRepository<Country>, DBRepository<Country>>();
            services.AddScoped<IPDOData<Country>, PDOData<Country>>();

            services.AddScoped<IDBRepository<FactoringConfiguration>, DBRepository<FactoringConfiguration>>();
            services.AddScoped<IPDOData<FactoringConfiguration>, PDOData<FactoringConfiguration>>();

            services.AddScoped<IDBRepository<XledgerConfiguration>, DBRepository<XledgerConfiguration>>();
            services.AddScoped<IPDOData<XledgerConfiguration>, PDOData<XledgerConfiguration>>();

            services.AddScoped<IDBRepository<ShopifyCollection>, DBRepository<ShopifyCollection>>();
            services.AddScoped<IPDOData<ShopifyCollection>, PDOData<ShopifyCollection>>();

            services.AddScoped<IDBRepository<ContactAddressRelation>, DBRepository<ContactAddressRelation>>();
            services.AddScoped<IPDOData<ContactAddressRelation>, PDOData<ContactAddressRelation>>();

            services.AddScoped<IDBRepository<ShopifyConfiguration>, DBRepository<ShopifyConfiguration>>();
            services.AddScoped<IPDOData<ShopifyConfiguration>, PDOData<ShopifyConfiguration>>();

            services.AddScoped<IDBRepository<ShopifyProductImage>, DBRepository<ShopifyProductImage>>();
            services.AddScoped<IPDOData<ShopifyProductImage>, PDOData<ShopifyProductImage>>();

            services.AddScoped<IDBRepository<ServiceContractType>, DBRepository<ServiceContractType>>();
            services.AddScoped<IPDOData<ServiceContractType>, PDOData<ServiceContractType>>();
            
            services.AddScoped<IDBRepository<ServiceContractSetting>, DBRepository<ServiceContractSetting>>();
            services.AddScoped<IPDOData<ServiceContractSetting>, PDOData<ServiceContractSetting>>();
            
            services.AddScoped<IDBRepository<ServiceContract>, DBRepository<ServiceContract>>();
            services.AddScoped<IPDOData<ServiceContract>, PDOData<ServiceContract>>();

            services.AddScoped<IDBRepository<ServiceContractFixedPriceAgreement>, DBRepository<ServiceContractFixedPriceAgreement>>();
            services.AddScoped<IPDOData<ServiceContractFixedPriceAgreement>, PDOData<ServiceContractFixedPriceAgreement>>();

            services.AddScoped<IDBRepository<ServiceContractEarningAndDiscount>, DBRepository<ServiceContractEarningAndDiscount>>();
            services.AddScoped<IPDOData<ServiceContractEarningAndDiscount>, PDOData<ServiceContractEarningAndDiscount>>();

            services.AddScoped<IDBRepository<ServiceContractHourPricing>, DBRepository<ServiceContractHourPricing>>();
            services.AddScoped<IPDOData<ServiceContractHourPricing>, PDOData<ServiceContractHourPricing>>();
            services.AddScoped<IDBRepository<ChangeLog>, DBRepository<ChangeLog>>();

            services.AddScoped<IDBRepository<DBAuditLog>, DBRepository<DBAuditLog>>();
            services.AddScoped<IPDOData<DBAuditLog>, PDOData<DBAuditLog>>();

            services.AddScoped<IDBRepository<OrderEmployeeBudget>, DBRepository<OrderEmployeeBudget>>();
            services.AddScoped<IPDOData<OrderEmployeeBudget>, PDOData<OrderEmployeeBudget>>();
            services.AddScoped<IDBRepository<InspectionDigiQuip>, DBRepository<InspectionDigiQuip>>();
            services.AddScoped<IPDOData<InspectionDigiQuip>, PDOData<InspectionDigiQuip>>();

            services.AddScoped<IDBRepository<InspectionReginn>, DBRepository<InspectionReginn>>();
            services.AddScoped<IPDOData<InspectionReginn>, PDOData<InspectionReginn>>();

            services.AddScoped<IDBRepository<ReginnConfiguration>, DBRepository<ReginnConfiguration>>();
            services.AddScoped<IPDOData<ReginnConfiguration>, PDOData<ReginnConfiguration>>();

            services.AddScoped<IDBRepository<CommercialInvoice>, DBRepository<CommercialInvoice>>();
            services.AddScoped<IPDOData<CommercialInvoice>, PDOData<CommercialInvoice>>();
            services.AddScoped<IDBRepository<CCSheetCountHistory>, DBRepository<CCSheetCountHistory>>();
            services.AddScoped<IPDOData<CCSheetCountHistory>, PDOData<CCSheetCountHistory>>();

            services.AddScoped<IDBRepository<ServiceContractFixedPriceAgreementHistory>, DBRepository<ServiceContractFixedPriceAgreementHistory>>();
            services.AddScoped<IPDOData<ServiceContractFixedPriceAgreementHistory>, PDOData<ServiceContractFixedPriceAgreementHistory>>();

            services.AddScoped<IDBRepository<ServiceContractHourPricingHistory>, DBRepository<ServiceContractHourPricingHistory>>();
            services.AddScoped<IPDOData<ServiceContractHourPricingHistory>, PDOData<ServiceContractHourPricingHistory>>();

            services.AddScoped<IDBRepository<ServiceContractEarningAndDiscountHistory>, DBRepository<ServiceContractEarningAndDiscountHistory>>();
            services.AddScoped<IPDOData<ServiceContractEarningAndDiscountHistory>, PDOData<ServiceContractEarningAndDiscountHistory>>();

            services.AddScoped<IDBRepository<OrderEmployeeBudget>, DBRepository<OrderEmployeeBudget>>();
            services.AddScoped<IPDOData<OrderEmployeeBudget>, PDOData<OrderEmployeeBudget>>();

            services.AddScoped<IDBRepository<ChecklistComment>, DBRepository<ChecklistComment>>();

            services.AddScoped<IDBRepository<StockSnapshotPrice>, DBRepository<StockSnapshotPrice>>();

            services.AddScoped<IDBRepository<HubspotConfiguration>, DBRepository<HubspotConfiguration>>();
            services.AddScoped<IPDOData<HubspotConfiguration>, PDOData<HubspotConfiguration>>();

            services.AddScoped<IDBRepository<CustomerIntegrationReference>, DBRepository<CustomerIntegrationReference>>();

            services.AddScoped<IDBRepository<ContactIntegrationReference>, DBRepository<ContactIntegrationReference>>();

            services.AddScoped<IDBRepository<ProductIntegrationReference>, DBRepository<ProductIntegrationReference>>();

            services.AddScoped<IDBRepository<SystemCertificate>, DBRepository<SystemCertificate>>();
            services.AddScoped<IPDOData<SystemCertificate>, PDOData<SystemCertificate>>();

            services.AddScoped<IDBRepository<WRepOrderTotals>, DBRepository<WRepOrderTotals>>();
            services.AddScoped<IPDOData<WRepOrderTotals>, PDOData<WRepOrderTotals>>();

            services.AddScoped<IDBRepository<DocumentFileName>, DBRepository<DocumentFileName>>();
            services.AddScoped<IPDOData<DocumentFileName>, PDOData<DocumentFileName>>();

            services.AddScoped<IDBRepository<ShopifyProductVariant>, DBRepository<ShopifyProductVariant>>();
            services.AddScoped<IPDOData<ShopifyProductVariant>, PDOData<ShopifyProductVariant>>();

            services.AddScoped<IDBRepository<DBAuditLogArchive>, DBRepository<DBAuditLogArchive>>();

            services.AddScoped<IDBRepository<Ticket>, DBRepository<Ticket>>();
            services.AddScoped<IPDOData<Ticket>, PDOData<Ticket>>();

            services.AddScoped<IDBRepository<TicketStatus>, DBRepository<TicketStatus>>();
            services.AddScoped<IPDOData<TicketStatus>, PDOData<TicketStatus>>();

            services.AddScoped<IDBRepository<TicketPriority>, DBRepository<TicketPriority>>();
            services.AddScoped<IPDOData<TicketPriority>, PDOData<TicketPriority>>();

            services.AddScoped<IDBRepository<TicketCategory>, DBRepository<TicketCategory>>();
            services.AddScoped<IPDOData<TicketCategory>, PDOData<TicketCategory>>();

            services.AddScoped<IDBRepository<TicketComment>, DBRepository<TicketComment>>();
            services.AddScoped<IPDOData<TicketComment>, PDOData<TicketComment>>();

            services.AddScoped<IDBRepository<TicketNote>, DBRepository<TicketNote>>();
            services.AddScoped<IPDOData<TicketNote>, PDOData<TicketNote>>();

            services.AddScoped<IDBRepository<TicketHistory>, DBRepository<TicketHistory>>();
            services.AddScoped<IPDOData<TicketHistory>, PDOData<TicketHistory>>();

            services.AddScoped<IDBRepository<TicketCustomField>, DBRepository<TicketCustomField>>();
            services.AddScoped<IPDOData<TicketCustomField>, PDOData<TicketCustomField>>();

            services.AddScoped<IDBRepository<TicketSupportForm>, DBRepository<TicketSupportForm>>();
            services.AddScoped<IPDOData<TicketSupportForm>, PDOData<TicketSupportForm>>();

            services.AddScoped<IDBRepository<TicketSupportFormField>, DBRepository<TicketSupportFormField>>();
            services.AddScoped<IPDOData<TicketSupportFormField>, PDOData<TicketSupportFormField>>();

            services.AddScoped<IDBRepository<TicketReminder>, DBRepository<TicketReminder>>();
            services.AddScoped<IPDOData<TicketReminder>, PDOData<TicketReminder>>();

            services.AddScoped<IDBRepository<TicketAutoAssignStatusSetting>, DBRepository<TicketAutoAssignStatusSetting>>();
            services.AddScoped<IPDOData<TicketAutoAssignStatusSetting>, PDOData<TicketAutoAssignStatusSetting>>();

            services.AddScoped<IDBRepository<TicketAutoAssignUserSetting>, DBRepository<TicketAutoAssignUserSetting>>();
            services.AddScoped<IPDOData<TicketAutoAssignUserSetting>, PDOData<TicketAutoAssignUserSetting>>();

            services.AddScoped<IDBRepository<TicketCall>, DBRepository<TicketCall>>();
            services.AddScoped<IPDOData<TicketCall>, PDOData<TicketCall>>();

            services.AddScoped<IDBRepository<TicketConfiguration>, DBRepository<TicketConfiguration>>();
            services.AddScoped<IPDOData<TicketConfiguration>, PDOData<TicketConfiguration>>();

            services.AddScoped<IDBRepository<OutlookObjectReference>, DBRepository<OutlookObjectReference>>();
            services.AddScoped<IPDOData<OutlookObjectReference>, PDOData<OutlookObjectReference>>();

            services.AddScoped<IDBRepository<MailConfiguration>, DBRepository<MailConfiguration>>();
            services.AddScoped<IPDOData<MailConfiguration>, PDOData<MailConfiguration>>();

            services.AddScoped<IDBRepository<MailAttachment>, DBRepository<MailAttachment>>();
            services.AddScoped<IPDOData<MailAttachment>, PDOData<MailAttachment>>();

            services.AddScoped<IDBRepository<MergedMail>, DBRepository<MergedMail>>();
            services.AddScoped<IPDOData<MergedMail>, PDOData<MergedMail>>();

            services.AddScoped<IDBRepository<Mail>, DBRepository<Mail>>();
            services.AddScoped<IPDOData<Mail>, PDOData<Mail>>();

            services.AddScoped<IDBRepository<RestrictedMail>, DBRepository<RestrictedMail>>();
            services.AddScoped<IPDOData<RestrictedMail>, PDOData<RestrictedMail>>();

            services.AddScoped<IDBRepository<NotificationMail>, DBRepository<NotificationMail>>();
            services.AddScoped<IPDOData<NotificationMail>, PDOData<NotificationMail>>();

            services.AddScoped<IDBRepository<EmailAccount>, DBRepository<EmailAccount>>();
            services.AddScoped<IPDOData<EmailAccount>, PDOData<EmailAccount>>();
            services.AddScoped<IDBRepository<EquipmentServiceContract>, DBRepository<EquipmentServiceContract>>();

            services.AddScoped<IDBRepository<DAL.Models.AvaliaTransparencyConfiguration>, DBRepository<DAL.Models.AvaliaTransparencyConfiguration>>();
            services.AddScoped<IDBRepository<CustomerIntegrationReference>, DBRepository<CustomerIntegrationReference>>();

            services.AddScoped<IDBRepository<OrderIntegrationReference>, DBRepository<OrderIntegrationReference>>();

            services.AddScoped<IDBRepository<ModuleFoldersForDMS>, DBRepository<ModuleFoldersForDMS>>();
            services.AddScoped<IPDOData<ModuleFoldersForDMS>, PDOData<ModuleFoldersForDMS>>();

            services.AddScoped<IDBRepository<RentalInvoiceIssue>, DBRepository<RentalInvoiceIssue>>();
            services.AddScoped<IDBRepository<ProductFavorite>, DBRepository<ProductFavorite>>();

            services.AddScoped<IDBRepository<ClickSendOwnNumber>, DBRepository<ClickSendOwnNumber>>();
            services.AddScoped<IPDOData<ClickSendOwnNumber>, PDOData<ClickSendOwnNumber>>();

            services.AddScoped<IDBRepository<TimeRange>, DBRepository<TimeRange>>();
            services.AddScoped<IPDOData<TimeRange>, PDOData<TimeRange>>();

            services.AddScoped<IDBRepository<Timer>, DBRepository<Timer>>();
            services.AddScoped<IPDOData<Timer>, PDOData<Timer>>();

            services.AddScoped<IDBRepository<BookingSetting>, DBRepository<BookingSetting>>();
            services.AddScoped<IPDOData<BookingSetting>, PDOData<BookingSetting>>();

            services.AddScoped<IDBRepository<CalendarSettings>, DBRepository<CalendarSettings>>();
            services.AddScoped<IPDOData<CalendarSettings>, PDOData<CalendarSettings>>();

            services.AddScoped<IDBRepository<HourIntegrationReference>, DBRepository<HourIntegrationReference>>();

            services.AddScoped<IDBRepository<OrderOverviewIntegrationReference>, DBRepository<OrderOverviewIntegrationReference>>();

            services.AddScoped<IDBRepository<GoogleConfiguration>, DBRepository<GoogleConfiguration>>();

            services.AddScoped<IDBRepository<WebhookConfiguration>, DBRepository<WebhookConfiguration>>();
            services.AddScoped<IPDOData<WebhookConfiguration>, PDOData<WebhookConfiguration>>();

            services.AddScoped<IDBRepository<WebhookLog>, DBRepository<WebhookLog>>();
            services.AddScoped<IPDOData<WebhookLog>, PDOData<WebhookLog>>();

            services.AddScoped<IDBRepository<ProductAlternative>, DBRepository<ProductAlternative>>();
            services.AddScoped<IPDOData<ProductAlternative>, PDOData<ProductAlternative>>();
        }
    }
}
