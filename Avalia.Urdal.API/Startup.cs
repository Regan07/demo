using AutoMapper;
using Avalia.Urdal.API.Configurations;
using Avalia.Urdal.API.Extensions;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.ServiceRegistrations;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.SignalR;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Hangfire.Dashboard;
using Hangfire.States;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using NLog;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.BLL;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DAL;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
using Avalia.Urdal.API.Middlewares;
using System.Reflection;
using Avalia.Urdal.API.Services.Ticketing;
using System.Net.Http;

namespace Avalia.Urdal.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            LogManager.Setup().LoadConfigurationFromFile(Path.Combine(Directory.GetCurrentDirectory(), "nlog.config"));
            Configuration = configuration;
            HostEnvironment = environment;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment HostEnvironment { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Configure GlitchTip for error tracking - skip in Development environment
            services.AddGlitchTip(Configuration, HostEnvironment);

            services.AddMvc(o =>
            {
                o.Filters.Add<EndpointTraceFilter>();
            });

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddMvc().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new LowercaseContractResolver();
                options.SerializerSettings.DateFormatString = "dd.MM.yyyyTHH.mm.ss";
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            }).AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix, opts => { opts.ResourcesPath = "Resources"; })
               .AddDataAnnotationsLocalization();

            services.AddHttpContextAccessor();

            services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<GzipCompressionProvider>();
            });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("CORS",
                     builder => builder.WithOrigins(Configuration["WebUrl"].TrimEnd('/'), Configuration["PwaUrl"].TrimEnd('/'), "digitool.no", "novapdigital.no")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials());
            });

            services.Configure<FormOptions>(options =>
            {
                options.MemoryBufferThreshold = Int32.MaxValue;
            });

            //AUTH
            services
                .AddAuthentication(option =>
                {
                    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

                })
                //.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(jwtBearerOptions =>
                {
                    jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateActor = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero, // Remove any default time skew (prevents early expiration)
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Configuration["Issuer"],
                        ValidAudience = Configuration["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["SigningKey"]))
                    };

                    jwtBearerOptions.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            // check HttpOnly Cookie
                            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                            if (context.Request.Cookies.ContainsKey("access_token"))
                            {
                                context.Token = context.Request.Cookies["access_token"];
                            }
                            //check for Authorization header
                            else if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                            {
                                context.Token = authHeader.Substring("Bearer ".Length).Trim();
                            } 
                            // If no cookie, check Query String (WebSockets, SignalR, Legacy)
                            else if (context.Request.Query.ContainsKey("access_token"))
                            {
                                context.Token = context.Request.Query["access_token"];
                            }
                            return Task.CompletedTask;
                        }
                    };

                });


            //Swagger API DOC
            services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("full", new OpenApiInfo { Title = "Digitool API", Version = "v1" });
                option.SwaggerDoc("public", new OpenApiInfo { Title = "Digitool Public API", Version = "v1" });

                // Custom DocInclusionPredicate to include/exclude endpoints based on GroupName
                option.DocInclusionPredicate((docName, apiDesc) =>
                {
                    if (docName == "public")
                    {
                        // Include only endpoints with the PublicEndpoint attribute
                        return apiDesc.CustomAttributes().OfType<PublicEndpointAttribute>().Any();
                    }
                    else if (docName == "full")
                    {
                        // Include all endpoints
                        return true;
                    }
                    return false;
                });

                option.CustomSchemaIds(x => x.FullName);
                option.SchemaFilter<NamespaceSchemaFilter>();
                option.DocumentFilter<LowercaseDocumentFilter>();
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Standard Authorization header using the Bearer scheme. Example: \"bearer {token}\"",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });

                option.OperationFilter<AuthorizationOperationFilter>();
            });

            // Hangfire
            services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(Configuration.GetConnectionString("HangfireDatabaseConnString"), new Hangfire.SqlServer.SqlServerStorageOptions
            {
                // Tune for lower DB/CPU pressure. Increase polling interval since 'low' queue can be delayed.
                QueuePollInterval = TimeSpan.FromSeconds(15),
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            }));

            // Global job filters for stability and resource control
            GlobalJobFilters.Filters.Add(new DisableConcurrentExecutionAttribute((int)TimeSpan.FromHours(1).TotalSeconds)); // prevent duplicate concurrent runs of the same job
            GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute
            {
                Attempts = 2,
                DelaysInSeconds = new[] { 60, 120 },
                OnAttemptsExceeded = AttemptsExceededAction.Delete
            });
            // Note: Do not set a global QueueAttribute here to avoid overriding explicit EnqueuedState("critical").

            // Add Hangfire server with constrained workers and queue priorities
            services.AddHangfireServer(options =>
            {
                // Reduce default worker count (Hangfire default is CPUs * 5, which can be too high)
                var cpu = Environment.ProcessorCount;
                options.WorkerCount = Math.Max(2, cpu); // 1x CPU, minimum 2
                // Queue priority order: 'pagination' is FIRST (highest priority), then 'critical', 'low', 'default'
                // Even if 100 jobs are queued in 'default', pagination jobs will always be processed first
                options.Queues = new[] { "pagination", "critical", "low", "default" };
                options.ServerCheckInterval = TimeSpan.FromMinutes(1);
                options.SchedulePollingInterval = TimeSpan.FromSeconds(30);
            });

            //signalR
            // services.AddSignalR();

            //auto mapper
            services.AddAutoMapper(typeof(AutoMapping));

            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddSingleton<Avalia.Urdal.API.Services.Interfaces.ITraceStore, Avalia.Urdal.API.Services.FileTraceStore>();
            services.AddSingleton<Avalia.Urdal.API.Services.Interfaces.IProjectDocsStore, Avalia.Urdal.API.Services.ProjectDocsStore>();
            services.AddSingleton<IAuthServices, AuthServices>();
            services.AddSingleton<ITenantProvider, TenantProvider>();

            services.AddSingleton<IApi1881Configuration>(Configuration.GetSection("Api1881Configuration").Get<Api1881Configuration>());
            services.AddSingleton<ISmtpConfiguration>(Configuration.GetSection("SmtpConfiguration").Get<SmtpConfiguration>());

            services.AddSingleton<IPDODataConfiguration>(Configuration.GetSection("PDODataConfiguration").Get<PDODataConfiguration>());
            services.AddSingleton<ISharePointFolderNames>(Configuration.GetSection("SharePointFolderNames").Get<SharePointFolderNames>());
            services.AddSingleton<IHolidayAPIConfiguration>(Configuration.GetSection("HolidayAPIConfiguration").Get<HolidayAPIConfiguration>());
            
            services.AddSingleton<IGraphAPIConfiguration>(Configuration.GetSection("GraphAPIConfig").Get<GraphAPIConfiguration>());
            services.AddSingleton<IGraphAPIConfigForNewMsConsent>(Configuration.GetSection("GraphAPIConfigForNewMsConsent").Get<GraphAPIConfigForNewMsConsent>());
            services.AddSingleton<IChecklistApiConfiguration>(Configuration.GetSection("ChecklistApiConfiguration").Get<ChecklistApiConfiguration>());
            services.AddSingleton<IProcessDiagramApiConfiguration>(Configuration.GetSection("ProcessDiagramApiConfiguration").Get<ProcessDiagramApiConfiguration>());
            services.AddSingleton<IUniMicroAPIConfiguration>(Configuration.GetSection("UniMicroAPIConfiguration").Get<UniMicroAPIConfiguration>());
            services.AddSingleton<IFikenAPIConfiguration>(Configuration.GetSection("FikenAPIConfiguration").Get<FikenAPIConfiguration>());
            
            services.AddSingleton<IBoligmappaAPIConfiguration>(Configuration.GetSection("BoligmappaAPIConfiguration").Get<BoligmappaAPIConfiguration>());
            services.AddSingleton<IStralforsAPIConfiguration>(Configuration.GetSection("StralforsAPIConfiguration").Get<StralforsAPIConfiguration>());
            services.AddSingleton<IVismaEAccountingAPIConfiguration>(Configuration.GetSection("VismaEAccountingAPIConfiguration").Get<VismaEAccountingAPIConfiguration>());
            services.AddSingleton<IAzureReceiptProcessConfiguration>(Configuration.GetSection("AzureReceiptProcessConfiguration").Get<AzureReceiptProcessConfiguration>());
            services.AddSingleton<ICompelloEInvoiceConfiguration>(Configuration.GetSection("CompelloEInvoiceConfiguration").Get<CompelloEInvoiceConfiguration>());
            services.AddSingleton<IDnbAPIConfiguration>(Configuration.GetSection("DnbAPIConfiguration").Get<DnbAPIConfiguration>());
            services.AddSingleton<INorgesBankAPIConfiguration>(Configuration.GetSection("NorgesBankAPIConfiguration").Get<NorgesBankAPIConfiguration>());
            
            services.AddSingleton<IDBServerOptions>(Configuration.GetSection("DBServerOptions").Get<DBServerOptions>());
            services.AddSingleton<IDigiQuipAppSettings>(Configuration.GetSection("DigiQuipAppSettings").Get<DigiQuipAppSettings>());
            services.AddSingleton<ILakksVismaSyncOrderlinesConfig>(Configuration.GetSection("LakksVismaSyncOrderlinesConfig").Get<LakksVismaSyncOrderlinesConfig>());
            services.AddSingleton<ICookieConfiguration>(Configuration.GetSection("CookieConfiguration").Get<CookieConfiguration>());
            services.AddSingleton<IMicrosoftIMAPConfig>(Configuration.GetSection("MicrosoftIMAPConfig").Get<MicrosoftIMAPConfig>());
            services.AddSingleton<IReginnAPIConfiguration>(Configuration.GetSection("ReginnAPIConfiguration").Get<ReginnAPIConfiguration>());
           
            services.Configure<ApiAuthenticationConfig>(Configuration.GetSection("ApiAuthentication"));
            services.AddScoped<StaticTokenAuthFilter>();


            services.AddScoped<IConnectionStringProvider, ConnectionStringProvider>();
            // services.AddHostedService<TicketBackgroundService>();

            services.AddScoped<WebVersionCheckingFilter>();


            //db entities
            services.dbEntitiesServicesRegistration_AppServices();
            //bll services
            services.RegisterBLLServices();
            //scoped services
            services.RegisterAppServices();

            services.AddHealthChecks();

            // HttpClientFactory: Tripletex named client
            // Note: BaseAddress is NOT set here because Tripletex base URL can vary per-tenant and is read from DB
            // inside TripletexServices. We still centralize timeouts/headers/handlers and always send absolute URIs.
            services.AddHttpClient("Tripletex", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(100);
                client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
                MaxConnectionsPerServer = 80,
                ConnectTimeout = TimeSpan.FromSeconds(50)
            });

            // HttpClientFactory: DigiQuip named client (separate pool and tuning)
            // BaseAddress not set; service sends absolute URLs from settings
            services.AddHttpClient("DigiQuip", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(100);
                client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
                MaxConnectionsPerServer = 50,
                ConnectTimeout = TimeSpan.FromSeconds(50)
            });

            // HttpClientFactory: AvaliaTransparency named client
            services.AddHttpClient("AvaliaTransparency", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(100);
                client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("gzip, deflate");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
                MaxConnectionsPerServer = 50,
                ConnectTimeout = TimeSpan.FromSeconds(50)
            });

            //configure spire
            string spireLicenseKey = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            // services.AddHostedService<ReminderJobV1>();//only this was enabled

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
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseDeveloperExceptionPage();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/public/swagger.json", $"Public API ({env.EnvironmentName})");
                c.SwaggerEndpoint("/swagger/full/swagger.json", $" API ({env.EnvironmentName})");
            });
            app.UseResponseCompression(); // it always use before serving static files

            app.UseMiddleware(typeof(ExceptionMiddlewareExtensions));
            app.UseStaticFiles(new StaticFileOptions()
            {
                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                    ctx.Context.Response.Headers.Add("Access-Control-Allow-Headers",
                      "Origin, X-Requested-With, Content-Type, Accept");
                },
            });

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Configuration["FilesStorageLocation"]),
                RequestPath = ""
            });


            app.UseHttpsRedirection();
            app.UseCors("CORS");
            app.UseRouting();
            app.UseMiddleware<QueryTokenMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
            
            // Add GlitchTip user context middleware after authentication
            app.UseMiddleware<GlitchTipUserContextMiddleware>();

            // For hangfiredashboard
            app.UseHangfireDashboard("/hangfire", new DashboardOptions()
            {
                Authorization = new[] { new HangFireCustomAuthorizationFilter(Configuration) }
            });

            // Register the recurring jobs (defaulted to 'low' queue)
            var lowQueueOptions = new RecurringJobOptions { QueueName = "low" };
            
            RecurringJob.AddOrUpdate<RecurringJobServices>("Renew_AllTenants_UniMicroToken", x => x.RenewAllTenantUniMicroTokensUsingHangfire(), "0 */6 * * *", lowQueueOptions); // every 6 hours
            RecurringJob.AddOrUpdate<RecurringJobServices>("Renew_AllTenants_SharepointSystemToken", x => x.RenewAllTenantSystemSharepointTokensUsingHangfire(), "*/45 * * * *", lowQueueOptions); // every 45 minutes
            
            RecurringJob.AddOrUpdate<RecurringJobServices>("CloseAllExpiredBookingUsingHangfire", x => x.CloseAllExpiredBookingUsingHangfire(), "*/1 * * * *", lowQueueOptions); // every minute
            RecurringJob.AddOrUpdate<RecurringJobServices>("SendProductsForPicking", x => x.SendProductsToBePicked(), "0 */1 * * *", lowQueueOptions); // every hour
            RecurringJob.AddOrUpdate<RecurringJobServices>("Renew_MailSubscriptions_And_Tokens", x => x.AutoRenewSubscriptionsAndTokens(), "0 * * * *", lowQueueOptions);

            
            // runs everyday midnight (12:00 AM)
            RecurringJob.AddOrUpdate<RecurringJobServices>("UpdateEquipmentOwnStatusWhenPastDueDate", x => x.UpdateEquipmentOwnStatusWhenPastDueDate(), "0 0 * * *", lowQueueOptions); // daily at 12:00 AM
            RecurringJob.AddOrUpdate<RecurringJobServices>("SyncAllTenantAzureConfigeOnChecklistApiUsingHangfire", x => x.SyncAllTenantAzureConfigeOnChecklistApiUsingHangfire(), "0 0 * * *"); // run a job at midnight (12:00 AM) every day
            
            RecurringJob.AddOrUpdate<RecurringJobServices>("AutoUpdateCurrencies", x => x.AutoUpdateCurrencies(), "0 0 * * *", lowQueueOptions); // using serviceworker
            RecurringJob.AddOrUpdate<RecurringJobServices>("CloseAllOpenTimerForAllTenants", x => x.CloseAllOpenTimerForAllTenants(), "0 0 * * *", lowQueueOptions); // daily at 12:00 AM


            // runs daily at 2:00 AM
            RecurringJob.AddOrUpdate<RecurringJobServices>("Send_Equipment_Inspection_Summary_On_Every_Month", x => x.SendEquipmentInspecitonSummary(), "0 2 * * *", lowQueueOptions);

            RecurringJob.AddOrUpdate<RecurringJobServices>("Send_Daily_Reminder_To_Employee", x => x.SendDailyNotificationReminder(), "0 2 * * *", lowQueueOptions);
            RecurringJob.AddOrUpdate<RecurringJobServices>("Send_Monthly_Expense_Report_To_Employee", x => x.SendMonthlyExpenseReportSummary(), "0 2 * * *", lowQueueOptions);

            // runs daily at 3:00 AM
            RecurringJob.AddOrUpdate<RecurringJobServices>("Upload_Visma_signed_pdf_to_dms", x => x.UploadVismaSignedDocumentsToDms(), "0 3 * * *", lowQueueOptions);
            RecurringJob.AddOrUpdate<RecurringJobServices>("UpdateWrepOrderTotals", x => x.UpdateWrepOrderTotals(3), "30 0 * * *", lowQueueOptions); // daily at 12:30 AM

            // runs daily at 8:00 AM
            RecurringJob.AddOrUpdate<RecurringJobServices>("Send_Equipment_Due_Date_Reminder_To_Customer", x => x.SendEquipmentDueDateReminderToCustomer(), "0 8 * * *", lowQueueOptions);

            app.UseEndpoints(endpoints =>
            {
               // endpoints.MapHub<DigitoolHub>("/digitoolhub"); //Signal R implementation
                endpoints.MapControllers();
                endpoints.MapHangfireDashboard();
            });
        }
    }
}
