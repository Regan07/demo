using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.ReportServices;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.API.Services.CoBuilder;
using Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.DashbaordCalender;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.RecurringJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Ticketing;
using Avalia.Urdal.API.Services.Hours;
using Avalia.Urdal.API.Services.Integration.Shopify;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.API.Services.Ticketing;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.ProductionDAL;
using Microsoft.Extensions.DependencyInjection;

namespace Avalia.Urdal.API.ServiceRegistrations
{
    public static class AppServicesRegistrationExtension
    {
        public static void RegisterAppServices(this IServiceCollection services)
        {
            services.AddTransient<IBoligmappaTokenServices, BoligmappaTokenServices>();
            services.AddTransient<IMailShareHangfireServices, MailShareHangfireServices>();
            services.AddTransient<IExpenseHangfireServices, ExpenseHangfireServices>();
            services.AddTransient<ISharepointTokenRenewalServices, SharepointTokenRenewalServices>();

            services.AddTransient<IBookingRecurringJobServices, BookingRecurringJobServices>();
            services.AddTransient<IOrderRecurringJobServices, OrderRecurringJobServices>();
            services.AddTransient<IEquipmentRecurringHangfireServices, EquipmentRecurringHangfireServices>();
            services.AddTransient<IDailyNotificationRecurringHangfireServices, DailyNotificationRecurringHangfireServices>();
            
            services.AddTransient<ITimerRecurringJobServices, TimerRecurringJobServices>();
            services.AddTransient<IVismaSignRecurringJobServices, VismaSignRecurringJobServices>();
            services.AddTransient<IUnimicroTokenServices, UnimicroTokenServices>();

            services.AddScoped<ITenantServices, TenantServices>();
            services.AddScoped<ITenantOpenServices, TenantOpenServices>();

            //DB background actions services
            services.AddScoped<IDBBackgroundActionsManager, DBBackgroundActionsManager>();
            services.AddScoped<IEquipmentDBActionsServices, EquipmentDBActionsServices>();
            services.AddScoped<ITurnoverSummaryDBActionsServices, TurnoverSummaryDBActionsServices>();

            //cache service
            services.AddSingleton<IRedisConnectionManager, RedisConnectionManager>();

            services.AddScoped<ISmtpMailboxServices, SmtpMailboxServices>();
            services.AddScoped<IPasswordResetServices, PasswordResetServices>();

            services.AddScoped<IPdfWatermarkServices, PdfWatermarkServices>();

            services.AddScoped<IAllChartsProcedureRepository, AllChartsProcedureRepository>();
            services.AddScoped<IProductionProcedureRepository, ProductionProcedureRepository>();

            services.AddScoped<IBackgroundJobServices, BackgroundJobServices>();
            services.AddScoped<IVismaBusinessServices, VismaBusinessServices>();
            services.AddScoped<ITwentyFourSevenServices, TwentyFourSevenServices>();
            services.AddScoped<IDashboardServices, DashboardServices>();
            services.AddScoped<IChemicalListServices, ChemicalListServices>();
            services.AddScoped<IOrderDashboardServices, OrderDashboardServices>();
            services.AddScoped<IUniMicroReportServices, UniMicroReportServices>();
            services.AddScoped<ISpireDocServices, SpireDocServices>();
            services.AddScoped<IProductServices, ProductServices>();
            services.AddScoped<IProductAlternativeServices, ProductAlternativeServices>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ISalesAccountServices, SalesAccountServices>();
            services.AddScoped<IInvoiceServices, InvoiceServices>();
            services.AddScoped<IEquipmentReportServices, EquipmentReportServices>();
            services.AddScoped<IEHFServices, EHFServices>();
            services.AddScoped<IPdfMergerServices, PdfMergerServices>();
            services.AddScoped<IOrderOverviewServices, OrderOverviewServices>();
            services.AddScoped<IOrderOverviewUtilityServices, OrderOverviewUtilityServices>();
            services.AddScoped<IDigicareServices, DigicareServices>();
            services.AddScoped<IHolidaysServices, HolidaysServices>();
            services.AddScoped<IUserStatusReportServices, UserStatusReportServices>();
            services.AddScoped<IBoligmappaServices, BoligmappaServices>();
            services.AddScoped<IStralforsServices, StralforsServices>();
            services.AddScoped<IUserAccessService, UserAccessService>();
            services.AddScoped<IPowerOfficeServices, PowerOfficeServices>();
            services.AddScoped<ISharePointTokenServices, SharePointTokenServices>();
            services.AddScoped<ISecondarySharePointGraphServices, SecondarySharePointGraphServices>();
            services.AddScoped<ISecondaryAzureStorageServices, SecondaryAzureStorageServices>();
            services.AddScoped<IOrderServices, OrderServices>();
            services.AddScoped<IHtmlToPdfConverter, HtmlToPdfConverter>();
            services.AddScoped<IEventServices, EventServices>();
            services.AddScoped<IInvoicePdfServices, InvoicePdfServices>();
            services.AddScoped<IChecklistApiServices, ChecklistApiServices>();
            services.AddScoped<IChecklistServices, ChecklistServices>();
            services.AddScoped<IDashbaordCalenderService, DashbaordCalenderService>();
            services.AddScoped<IOrderChartsService, OrderChartsService>();
            services.AddScoped<ICoBuilderService, CoBuilderService>();
            services.AddScoped<ICoBuilderTokenService, CoBuilderTokenService>();
            services.AddScoped<ITripletexServices, TripletexServices>();
            services.AddScoped<ISyncForIntegrations, SyncForIntegrations>();
            services.AddScoped<IHoursService, HoursService>();
            services.AddScoped<ICommonSettingService, CommonSettingService>();
            services.AddScoped<IBuildingServices, BuildingServices>();
            services.AddScoped<ITranslationsReportServices, TranslationsReportServices>();
            services.AddScoped<IProjectServices, ProjectServices>();
            services.AddScoped<IApi1881Services, Api1881Services>();
            services.AddScoped<ISmsServices, SmsServices>();
            services.AddScoped<IOutlookServices, OutlookServices>();
            services.AddScoped<IDnbCurrencyServices, DnbCurrencyServices>();
            services.AddScoped<IReginnServices, ReginnServices>();

            // FieldCustomization management
            services.AddScoped<IFieldCustomizationService, FieldCustomizationService>();

            services.AddScoped<IAvaliaTransparencyServices, AvaliaTransparencyServices>();
            services.AddScoped<INorgesBankCurrencyServices, NorgesBankCurrencyServices>();

            services.AddScoped<IUniMicroServices, UniMicroServices>();
            services.AddScoped<IFikenServices, FikenServices>();
            services.AddScoped<IDuettServices, DuettServices>();
            services.AddScoped<ICordelServices, CordelServices>();
            services.AddScoped<IVismaServices, VismaServices>();
            services.AddScoped<IVismaSignServices, VismaSignServices>();
            services.AddScoped<IVismaEAccountingServices, VismaEAccountingServices>();
            services.AddScoped<IProcessDiagramApiServices, ProcessDiagramApiServices>();
            services.AddScoped<IGoogleServices, GoogleServices>();


            //document management related
            services.AddScoped<IDocumentManagementServices, DocumentManagementServices>();
            services.AddScoped<ISharePointGraphServices, SharePointGraphServices>();

            services.AddScoped<IMailServices, MailServices>();
            services.AddScoped<IMailGraphServices, MailGraphServices>();

            services.AddScoped<IAzureStorageServices, AzureStorageServices>();
            services.AddScoped<ISharePointFolderServices, SharePointFolderServices>();
            services.AddScoped<IModuleFolderServices, ModuleFolderServices>();
            services.AddScoped<IAzureFolderServices, AzureFolderServices>();
            services.AddScoped<IAzureBlobServices, AzureBlobServices>();


            //offer
            services.AddScoped<IOfferOrderOverviewService, OfferOrderOverviewService>();
            services.AddScoped<IOfferServices, OfferServices>();

            services.AddScoped<IStockServices, StockServices>();
            services.AddScoped<IWarehouseServices, WarehouseServices>();
            services.AddScoped<ICCSheetServices, CCSheetServices>();

            // services.AddScoped<IBinServices, BinServices>();

            services.AddScoped<ISensorDashboardServices, SensorDashboardServices>();
            services.AddScoped<IOpenCallbackServices, OpenCallbackServices>();

            services.AddScoped<IProductPriceHistoryServices, ProductPriceHistoryServices>();
            services.AddScoped<IPcKasseDashboardServices, PcKasseDashboardServices>();

            services.AddScoped<IBudgetServices, BudgetServices>();

            services.AddScoped<ITimeAndLeaveServices, TimeAndLeaveServices>();

            /* Broderi serices */
            services.AddScoped<IShopboxServices, ShopboxServices>();
            services.AddScoped<IOpencartServices, OpencartServices>();
            services.AddScoped<IDeviationServices, DeviationServices>();

            /* Order equipment rental */
            services.AddScoped<IOrderRentalEquipmentServices, OrderRentalEquipmentServices>();

            // Default mail content
            services.AddScoped<IDefaultMailContentServices, DefaultMailContentServices>();

            services.AddScoped<IChemicalListServices, ChemicalListServices>();
            services.AddScoped<IProductionOrderServices, ProductionOrderServices>();
            services.AddScoped<IReturnProductionServices, ReturnProductionServices>();

            services.AddScoped<ICurrencyServices, CurrencyServices>();
            services.AddScoped<ICalendarServices, CalendarServices>();

            services.AddScoped<ILeadService, LeadService>();
            services.AddScoped<ICallHistoryService, CallHistoryService>();

            services.AddScoped<IVismaLakksServices, VismaLakksServices>();

            services.AddScoped<IInspectionServices, InspectionServices>();
            services.AddScoped<IContactServices, ContactServices>();
            services.AddScoped<ISmtp2GoServices, Smtp2GoServices>();

            services.AddScoped<IPricesCalculationServices, PricesCalculationServices>();
            services.AddScoped<IMailHistoryTrackingServices, MailHistoryTrackingServices>();
            
            // Webhook services
            services.AddScoped<IWebhookServices, WebhookServices>();
            services.AddScoped<IWebhookTriggerServices, WebhookTriggerServices>();
            
            services.AddScoped<IDeviationBackgroundJob, DeviationBackgroundJob>();

            services.AddScoped<ICostAccountServices, CostAccountServices>();

            services.AddScoped<IBookingServices, BookingServices>();
            services.AddScoped<IBookingMailContentServices, BookingMailContentServices>();
            services.AddScoped<IServiceContractServices, ServiceContractServices>();

            services.AddScoped<IDigiQuipServices, DigiQuipServices>();
            services.AddScoped<IHubspotServices, HubspotServices>();
            services.AddScoped<IModuleServices, ModuleServices>();

            services.AddScoped<ITimerServices, TimerServices>();

            //Hangfire services
            services.AddScoped<IAppointmentBackgroundServices, AppointmentBackgroundServices>();
            services.AddScoped<IProductHangfireServices, ProductHangfireServices>();
            services.AddScoped<ITripletexHangfireServices, TripletexHangfireServices>();
            services.AddScoped<IUniMicroHangfireServices, UniMicroHangfireServices>();
            services.AddScoped<IDuettHangfireServices, DuettHangfireServices>();
            services.AddScoped<IMailHistoryHangfireServices, MailHistoryHangfireServices>();
            services.AddScoped<IOutlookHangfireServices, OutlookHangfireServices>();
            services.AddScoped<INotificationHangfireServices, NotificationHangfireServices>();
            services.AddScoped<IEquipmentHangfireServices, EquipmentHangfireServices>();
            services.AddScoped<ICustomerHangfireServices, CustomerHangfireServices>();
            services.AddScoped<IBookingHangfireServices, BookingHangfireServices>();
            services.AddScoped<ICordelHangfireServices, CordelHangfireServices>();
            services.AddScoped<IOrderProductServices, OrderProductServices>();
            services.AddScoped<IVismaLakksHangfireServices, VismaLakksHangfireServices>();
            services.AddScoped<ICertificateServices, CertificateServices>();
            services.AddScoped<ITurnOverReportServices, TurnOverReportServices>();
            services.AddScoped<IFactoringServices, FactoringServices>();
            services.AddScoped<IXledgerServices, XledgerServices>();
            services.AddScoped<IChecklistBackgroundJobHangfireServices, ChecklistBackgroundJobHangfireServices>();
            services.AddScoped<IProductsToBePickedHangfireServices, ProductsToBePickedHangfireServices>();
            services.AddScoped<ICurrencyHangfireServices, CurrencyHangfireServices>();

            services.AddScoped<IShopifyHelperServices, ShopifyHelperServices>();
            services.AddScoped<IShopifyIncomingCustomerServices, ShopifyIncomingCustomerServices>();
            services.AddScoped<IShopifyCustomerServices, ShopifyCustomerServices>();
            services.AddScoped<IShopifyCustomerHelperServices, ShopifyCustomerHelperServices>();
            services.AddScoped<IShopifyOrderServices, ShopifyOrderServices>();
            services.AddScoped<IShopifyPickingServices, ShopifyPickingServices>();
            services.AddScoped<IShopifyProductServices, ShopifyProductServices>();
            services.AddScoped<IFIFOCostCalculationServices, FIFOCostCalculationServices>();
            services.AddScoped<IShopifyFixedPriceFromDiscountMatrixHangfireServices, ShopifyFixedPriceFromDiscountMatrixHangfireServices>();
            services.AddScoped<IEmailAccountServices, EmailAccountServices>();
            services.AddScoped<ITicketMailGraphServices, TicketMailGraphServices>();
            services.AddScoped<ISharePointSettingAndCredentialServices, SharePointSettingAndCredentialServices>();
            services.AddScoped<ITicketCategoriesService, TicketCategoriesService>();
            services.AddScoped<ITicketPriorityService, TicketPriorityService>();
            services.AddScoped<ITicketService, TicketService>();
            services.AddScoped<ITicketStatusService, TicketStatusService>();
            services.AddScoped<ITicketHistoryService, TicketHistoryService>();
            services.AddScoped<ITicketMailServices, TicketMailServices>();


            services.AddScoped<ITicketReminderHangfireServices, TicketReminderHangfireServices>();
            services.AddScoped<ITicketHangfireServices, TicketHangfireServices>();
            services.AddScoped<IShopifyStockHangfireServices, ShopifyStockHangfireServices>();
            services.AddScoped<IShopifyCustomerServicesNew, ShopifyCustomerServicesNew>();

            services.AddScoped<ILocalStorageFallback, LocalStorageFallback>();
            services.AddScoped<IAzureStorageFailureTracker, AzureStorageFailureTracker>();
            services.AddScoped<IClickSendServices, ClickSendServices>();

            services.AddScoped<IGLNService, GLNService>();
        }
    }
}
