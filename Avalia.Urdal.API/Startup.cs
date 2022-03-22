using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.API.Configurations;
using Avalia.Urdal.API.Extensions;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.Swagger;
using Avalia.Urdal.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.API.ReportServices;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.CronJobs;
using Avalia.Urdal.API.Services.CronJobs.Services;
using Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.API.Services.NotificationServices;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.API.Services.DashbaordCalender;
using Avalia.Urdal.DAL.AllChartsDAL;
using Avalia.Urdal.API.Services.Charts;
using Avalia.Urdal.API.Models.CoBuilder.Configurations;
using Avalia.Urdal.API.Services.CoBuilder;
using Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken;
using Avalia.Urdal.API.Services.UserAccess;
using Avalia.Urdal.API.Services.Hours;
using Avalia.Urdal.API.Services.Customers;
//using Quartz;

namespace Avalia.Urdal.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            LogManager.LoadConfiguration(String.Concat(Directory.GetCurrentDirectory(), "/nlog.config"));
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1).
               AddJsonOptions(
                   options => {
                       options.SerializerSettings.ContractResolver = new LowercaseContractResolver();
                       options.SerializerSettings.DateFormatString = "dd.MM.yyyyTHH.mm.ss";
                   }
               ).AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix, opts => { opts.ResourcesPath = "Resources"; }).AddDataAnnotationsLocalization();

            services.AddHttpContextAccessor();
            //CORS
            services.AddCors(options =>
            {
                options.AddPolicy("CORS", corsPolicyBuilder => corsPolicyBuilder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            //AUTH
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(jwtBearerOptions =>
                {
                    jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateActor = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Configuration["Issuer"],
                        ValidAudience = Configuration["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["SigningKey"]))
                    };
                });

            //Swagger API DOC
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info { Title = "API", Version = "v1" });
                c.DocumentFilter<LowercaseDocumentFilter>();
                c.AddSecurityDefinition("oauth2", new ApiKeyScheme
                {
                    Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
                    In = "header",
                    Name = "Authorization",
                    Type = "apiKey"
                });

                c.OperationFilter<SecurityRequirementsOperationFilter>();
            });

            //auto mapper
            services.AddAutoMapper(typeof(Startup));

            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddTransient<IStartupFilter, DBMigrationFilter>();


            services.AddSingleton<IAuthServices, AuthServices>();
            services.AddSingleton<ISmtpConfiguration>(Configuration.GetSection("SmtpConfiguration").Get<SmtpConfiguration>());
            services.AddSingleton<IPDODataConfiguration>(Configuration.GetSection("PDODataConfiguration").Get<PDODataConfiguration>());
            services.AddSingleton<IFTPConfiguration>(Configuration.GetSection("FTPConfiguration").Get<FTPConfiguration>());
            services.AddSingleton<ISharePointFolderNames>(Configuration.GetSection("SharePointFolderNames").Get<SharePointFolderNames>());
            services.AddSingleton<IHolidayAPIConfiguration>(Configuration.GetSection("HolidayAPIConfiguration").Get<HolidayAPIConfiguration>());
            services.AddSingleton<IPowerOfficeConfiguration>(Configuration.GetSection("PowerOfficeConfiguration").Get<PowerOfficeConfiguration>());
            services.AddSingleton<IGraphAPIConfiguration>(Configuration.GetSection("GraphAPIConfig").Get<GraphAPIConfiguration>());
            services.AddSingleton<IChecklistApiConfiguration>(Configuration.GetSection("ChecklistApiConfiguration").Get<ChecklistApiConfiguration>());
            services.AddSingleton<ICoBuilderAPIConfiguration>(Configuration.GetSection("CoBuilderAPIConfiguration").Get<CoBuilderAPIConfiguration>());
            // services.AddSingleton<ISharePointServices, SharePointServices>();

            services.AddScoped<WebVersionCheckingFilter>();

            //scoped services
            services.AddScoped<IDashboardServices, DashboardServices>();
            services.AddScoped<IUniMicroReportServices, UniMicroReportServices>();
            services.AddScoped<IDocumentTemplateServices, DocumentTemplateServices>();
            services.AddScoped<IProductServices, ProductServices>();
            services.AddScoped<ICustomerService, CustomerService>(); 
            services.AddScoped<IInvoiceServices, InvoiceServices>();
            services.AddScoped<ISharePointFolderServices, SharePointFolderServices>();
            services.AddScoped<IEquipmentReportServices, EquipmentReportServices>();
            services.AddScoped<IEHFServices, EHFServices>();
            services.AddScoped<IPdfMergerServices, PdfMergerServices>();
            services.AddScoped<IOrderOverviewServices, OrderOverviewServices>();
            services.AddScoped<IHolidaysServices, HolidaysServices>();
            services.AddScoped<IUserStatusReportServices, UserStatusReportServices>();
            services.AddScoped<IUserAccessService, UserAccessService>();
            services.AddScoped<IPowerOfficeServices, PowerOfficeServices>();
            services.AddScoped<ISharePointGraphServices, SharePointGraphServices>();
            services.AddScoped<ISecondarySharePointGraphServices, SecondarySharePointGraphServices>();
            services.AddScoped<IOrderServices, OrderServices>();
            services.AddScoped<IHtmlToPdfConverter, HtmlToPdfConverter>();
            services.AddScoped<IEventServices, EventServices>();
            services.AddScoped<IChecklistApiServices, ChecklistApiServices>();
            services.AddSingleton<IErrorTrackerService, ErrorTrackerService>();
            services.AddScoped<INotificationTemplateService, NotificationTemplateService>();
            services.AddScoped<IDashbaordCalenderService, DashbaordCalenderService>();
            services.AddScoped<IOrderChartsService, OrderChartsService>();
            services.AddScoped<ICoBuilderService, CoBuilderService>();
            services.AddScoped<ICoBuilderTokenService, CoBuilderTokenService>();
            services.AddScoped<ITripletexServices, TripletexServices>();
            services.AddScoped<ISyncForIntegrations, SyncForIntegrations>();
            services.AddScoped<IHoursService, HoursService>();
            //db entities
            services.AddScoped<IAllChartsProcedureRepository, AllChartsProcedureRepository>();
            services.AddScoped<IDBProcedureRepository, DBProcedureRepository>();

            services.AddScoped<IDBRepository<SharePointSetting>, DBRepository<SharePointSetting>>();
            services.AddScoped<IPDOData<SharePointSetting>, PDOData<SharePointSetting>>();

            services.AddScoped<IDBRepository<SharePointCredential>, DBRepository<SharePointCredential>>();
            services.AddScoped<IPDOData<SharePointCredential>, PDOData<SharePointCredential>>();

            services.AddScoped<IDBRepository<DAL.Models.Contact>, DBRepository<DAL.Models.Contact>>();
            services.AddScoped<IPDOData<DAL.Models.Contact>, PDOData<DAL.Models.Contact>>();

            services.AddScoped<IDBRepository<ContactAddress>, DBRepository<ContactAddress>>();
            services.AddScoped<IPDOData<ContactAddress>, PDOData<ContactAddress>>();

            services.AddScoped<IDBRepository<CustomerAddress>, DBRepository<CustomerAddress>>();
            services.AddScoped<IPDOData<CustomerAddress>, PDOData<CustomerAddress>>();

            services.AddScoped<IDBRepository<Customer>, DBRepository<Customer>>();
            services.AddScoped<IPDOData<Customer>, PDOData<Customer>>();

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

            services.AddScoped<IDBRepository<Equipment>, DBRepository<Equipment>>();
            services.AddScoped<IPDOData<Equipment>, PDOData<Equipment>>();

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

            services.AddScoped<IDBRepository<UserAccess>, DBRepository<UserAccess>>();
            services.AddScoped<IPDOData<UserAccess>, PDOData<UserAccess>>();

            services.AddScoped<IDBRepository<WebPage>, DBRepository<WebPage>>();
            services.AddScoped<IPDOData<WebPage>, PDOData<WebPage>>();

            services.AddScoped<IDBRepository<UserImage>, DBRepository<UserImage>>();
            services.AddScoped<IPDOData<UserImage>, PDOData<UserImage>>();

            services.AddScoped<IDBRepository<UserRole>, DBRepository<UserRole>>();
            services.AddScoped<IPDOData<UserRole>, PDOData<UserRole>>();

            services.AddScoped<IDBRepository<Product>, DBRepository<Product>>();
            services.AddScoped<IPDOData<Product>, PDOData<Product>>();

            services.AddScoped<IDBRepository<ProductAttachment>, DBRepository<ProductAttachment>>();
            services.AddScoped<IPDOData<ProductAttachment>, PDOData<ProductAttachment>>();

            services.AddScoped<IDBRepository<ExpertiseAttachment>, DBRepository<ExpertiseAttachment>>();
            services.AddScoped<IPDOData<ExpertiseAttachment>, PDOData<ExpertiseAttachment>>();

            services.AddScoped<IDBRepository<ChemicalListAttachment>, DBRepository<ChemicalListAttachment>>();
            services.AddScoped<IPDOData<ChemicalListAttachment>, PDOData<ChemicalListAttachment>>();

            services.AddScoped<IDBRepository<ProductGroup>, DBRepository<ProductGroup>>();
            services.AddScoped<IPDOData<ProductGroup>, PDOData<ProductGroup>>();

            services.AddScoped<IDBRepository<ProductTax>, DBRepository<ProductTax>>();
            services.AddScoped<IPDOData<ProductTax>, PDOData<ProductTax>>();

            services.AddScoped<IDBRepository<ProductType>, DBRepository<ProductType>>();
            services.AddScoped<IPDOData<ProductType>, PDOData<ProductType>>();

            services.AddScoped<IDBRepository<ProductUnit>, DBRepository<ProductUnit>>();
            services.AddScoped<IPDOData<ProductUnit>, PDOData<ProductUnit>>();

            services.AddScoped<IDBRepository<ProductDiscount>, DBRepository<ProductDiscount>>();
            services.AddScoped<IPDOData<ProductDiscount>, PDOData<ProductDiscount>>();

            services.AddScoped<IDBRepository<AbsenceType>, DBRepository<AbsenceType>>();
            services.AddScoped<IPDOData<AbsenceType>, PDOData<AbsenceType>>();

            services.AddScoped<IDBRepository<MonthLock>, DBRepository<MonthLock>>();
            services.AddScoped<IPDOData<MonthLock>, PDOData<MonthLock>>();

            services.AddScoped<IDBRepository<OrderProduct>, DBRepository<OrderProduct>>();
            services.AddScoped<IPDOData<OrderProduct>, PDOData<OrderProduct>>();

            services.AddScoped<IDBRepository<ProductPriceList>, DBRepository<ProductPriceList>>();
            services.AddScoped<IPDOData<ProductPriceList>, PDOData<ProductPriceList>>();

            services.AddScoped<IDBRepository<Project>, DBRepository<Project>>();
            services.AddScoped<IPDOData<Project>, PDOData<Project>>();

            services.AddScoped<IDBRepository<CheckList>, DBRepository<CheckList>>();
            services.AddScoped<IPDOData<CheckList>, PDOData<CheckList>>();

            services.AddScoped<IDBRepository<OrderChecklist>, DBRepository<OrderChecklist>>();
            services.AddScoped<IPDOData<OrderChecklist>, PDOData<OrderChecklist>>();

            services.AddScoped<IDBRepository<EquipmentChecklist>, DBRepository<EquipmentChecklist>>();
            services.AddScoped<IPDOData<EquipmentChecklist>, PDOData<EquipmentChecklist>>();

            services.AddScoped<IDBRepository<CommonChecklist>, DBRepository<CommonChecklist>>();
            services.AddScoped<IPDOData<CommonChecklist>, PDOData<CommonChecklist>>();

            services.AddScoped<IDBRepository<EquipmentType>, DBRepository<EquipmentType>>();
            services.AddScoped<IPDOData<EquipmentType>, PDOData<EquipmentType>>();

            services.AddScoped<IDBRepository<Refrigerant>, DBRepository<Refrigerant>>();
            services.AddScoped<IPDOData<Refrigerant>, PDOData<Refrigerant>>();

            services.AddScoped<IDBRepository<BuildingContact>, DBRepository<BuildingContact>>();
            services.AddScoped<IPDOData<BuildingContact>, PDOData<BuildingContact>>();

            services.AddScoped<IDBRepository<OrderType>, DBRepository<OrderType>>();
            services.AddScoped<IPDOData<OrderType>, PDOData<OrderType>>();

            services.AddScoped<IDBRepository<OrderStandard>, DBRepository<OrderStandard>>();
            services.AddScoped<IPDOData<OrderStandard>, PDOData<OrderStandard>>();

            services.AddScoped<IDBRepository<ToDoStatusType>, DBRepository<ToDoStatusType>>();
            services.AddScoped<IPDOData<ToDoStatusType>, PDOData<ToDoStatusType>>();
            //OrderImage
            services.AddScoped<IDBRepository<OrderImage>, DBRepository<OrderImage>>();
            services.AddScoped<IPDOData<OrderImage>, PDOData<OrderImage>>();

            services.AddScoped<IDBRepository<ExpertiseType>, DBRepository<ExpertiseType>>();
            services.AddScoped<IPDOData<ExpertiseType>, PDOData<ExpertiseType>>();

            services.AddScoped<IDBRepository<Module>, DBRepository<Module>>();
            services.AddScoped<IPDOData<Module>, PDOData<Module>>();

            services.AddScoped<IDBRepository<DocumentTemplate>, DBRepository<DocumentTemplate>>();
            services.AddScoped<IPDOData<DocumentTemplate>, PDOData<DocumentTemplate>>();

            services.AddScoped<IDBRepository<OrderEquipment>, DBRepository<OrderEquipment>>();
            services.AddScoped<IPDOData<OrderEquipment>, PDOData<OrderEquipment>>();

            services.AddScoped<IDBRepository<OrderBuilding>, DBRepository<OrderBuilding>>();
            services.AddScoped<IPDOData<OrderBuilding>, PDOData<OrderBuilding>>();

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

            services.AddScoped<IDBRepository<CommonSetting>, DBRepository<CommonSetting>>();
            services.AddScoped<IPDOData<CommonSetting>, PDOData<CommonSetting>>();

            services.AddScoped<IDBRepository<BuildingHistory>, DBRepository<BuildingHistory>>();
            services.AddScoped<IPDOData<BuildingHistory>, PDOData<BuildingHistory>>();

            services.AddScoped<IDBRepository<Invoice>, DBRepository<Invoice>>();
            services.AddScoped<IPDOData<Invoice>, PDOData<Invoice>>();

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

            services.AddScoped<IDBRepository<InvoiceAttachment>, DBRepository<InvoiceAttachment>>();
            services.AddScoped<IPDOData<InvoiceAttachment>, PDOData<InvoiceAttachment>>();

            services.AddScoped<IDBRepository<InvoiceAttachmentFile>, DBRepository<InvoiceAttachmentFile>>();
            services.AddScoped<IPDOData<InvoiceAttachmentFile>, PDOData<InvoiceAttachmentFile>>();
            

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

            services.AddScoped<IDBRepository<EventLocation>, DBRepository<EventLocation>>();
            services.AddScoped<IPDOData<EventLocation>, PDOData<EventLocation>>();

            services.AddScoped<IDBRepository<NotificationTemplate>, DBRepository<NotificationTemplate>>();
            services.AddScoped<IPDOData<NotificationTemplate>, PDOData<NotificationTemplate>>();

            services.AddScoped<IDBRepository<ToDoList>, DBRepository<ToDoList>>();
            services.AddScoped<IPDOData<ToDoList>, PDOData<ToDoList>>();

            services.AddScoped<IDBRepository<ToDo>, DBRepository<ToDo>>();
            services.AddScoped<IPDOData<ToDo>, PDOData<ToDo>>();

            services.AddScoped<IDBRepository<TripletexSetting>, DBRepository<TripletexSetting>>();
            services.AddScoped<IPDOData<TripletexSetting>, PDOData<TripletexSetting>>();

            //NotificationsQueueEmail & HostedService services
            services.AddSingleton<IReminderProcedureRepository, ReminderProcedureRepository>();
            services.AddSingleton<IDBRepository<NotificationsQueueEmail>, DBRepository<NotificationsQueueEmail>>();
            services.AddSingleton<IPDOData<NotificationsQueueEmail>, PDOData<NotificationsQueueEmail>>();

            services.AddSingleton<IManageNotificationsService, ManageNotificationsService>();
            services.AddSingleton<ISendNotificationsService, SendNotificationsService>();
            services.AddSingleton<INotificationTypesService, NotificationTypesService>();// Iho
            //services.AddHostedService<ReminderJob>();
            services.AddHostedService<ReminderJobV1>();
            // every 5 minutes
            //services.AddCronJob<AdvanceCronJob>(c =>
            //{
            //    c.TimeZoneInfo = TimeZoneInfo.Local;
            //    c.CronExpression = @"*/10 * * * *";
            //});
            //// MyCronJob2 calls the scoped service MyScopedService  minute-by-minute
            //services.AddCronJob<MyCronJob1>(c =>
            //{
            //    c.TimeZoneInfo = TimeZoneInfo.Local;
            //    c.CronExpression = @"* * * * *";
            //});

            //12:50 PM daily.
            //services.AddCronJob<MyCronJob1>(c =>
            //{
            //    c.TimeZoneInfo = TimeZoneInfo.Local;
            //    c.CronExpression = @"50 12 * * *";
            //});

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseMiddleware(typeof(ExceptionMiddlewareExtensions));
            app.UseStaticFiles();


            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), 
            // specifying the Swagger JSON endpoint.
            if (env.IsStaging())
            {
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/urdalapi/swagger/v1/swagger.json", $" API ({env.EnvironmentName})");
                });
            }
            else
            {
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", $" API ({env.EnvironmentName})");
                });
            }

            app.UseHttpsRedirection();
            app.UseCors("CORS");
            app.UseAuthentication();
            app.UseMvc();
        }
    }
}
