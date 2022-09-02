using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.API.Configurations;
using Avalia.Urdal.API.Extensions;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.Swagger;
using Avalia.Urdal.API.Models;
using System.Text;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.CronJobs;
using Avalia.Urdal.API.Models.CoBuilder.Configurations;
using Avalia.Urdal.API.ServiceRegistrations;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
            services.AddMvc();

            services.AddMvc().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new LowercaseContractResolver();
                options.SerializerSettings.DateFormatString = "dd.MM.yyyyTHH.mm.ss";
            }).AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix, opts => { opts.ResourcesPath = "Resources"; })
               .AddDataAnnotationsLocalization();

            /* services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1).
                AddJsonOptions(
                    options => {
                        options.SerializerSettings.ContractResolver = new LowercaseContractResolver();
                        options.SerializerSettings.DateFormatString = "dd.MM.yyyyTHH.mm.ss";
                    }
                ).AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix, opts => { opts.ResourcesPath = "Resources"; }).AddDataAnnotationsLocalization();
 */
            services.AddHttpContextAccessor();
            //CORS
            services.AddCors(options =>
            {
                options.AddPolicy("CORS", corsPolicyBuilder => corsPolicyBuilder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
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
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = Configuration["Issuer"],
                        ValidAudience = Configuration["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["SigningKey"]))
                    };

                });
            

            //Swagger API DOC
            services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "Digitool API", Version = "v1" });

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
            /*services.AddSwaggerGen(c =>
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
            });*/

            //auto mapper
            services.AddAutoMapper(typeof(Startup));

            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddTransient<IStartupFilter, DBMigrationFilter>();
            services.AddSingleton<IAuthServices, AuthServices>();
            services.AddSingleton<ITenantProvider, TenantProvider>();

            services.AddSingleton<IApi1881Configuration>(Configuration.GetSection("Api1881Configuration").Get<Api1881Configuration>());
            services.AddSingleton<ISmtpConfiguration>(Configuration.GetSection("SmtpConfiguration").Get<SmtpConfiguration>());
            services.AddSingleton<IPDODataConfiguration>(Configuration.GetSection("PDODataConfiguration").Get<PDODataConfiguration>());
            services.AddSingleton<ISharePointFolderNames>(Configuration.GetSection("SharePointFolderNames").Get<SharePointFolderNames>());
            services.AddSingleton<IHolidayAPIConfiguration>(Configuration.GetSection("HolidayAPIConfiguration").Get<HolidayAPIConfiguration>());
            services.AddSingleton<IGraphAPIConfiguration>(Configuration.GetSection("GraphAPIConfig").Get<GraphAPIConfiguration>());
            services.AddSingleton<IChecklistApiConfiguration>(Configuration.GetSection("ChecklistApiConfiguration").Get<ChecklistApiConfiguration>());
            services.AddSingleton<IClickSendConfiguration>(Configuration.GetSection("ClickSendConfiguration").Get<ClickSendConfiguration>());
            services.AddSingleton<IUniMicroAPIConfiguration>(Configuration.GetSection("UniMicroAPIConfiguration").Get<UniMicroAPIConfiguration>());

            services.AddScoped<WebVersionCheckingFilter>();

            //scoped services
            services.RegisterAppServices();
            //db entities
            services.dbEntitiesServicesRegistration_AppServices();

            services.AddHealthChecks();

            services.AddHostedService<ReminderJobV1>();//only this was enabled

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
            // if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", $" API ({env.EnvironmentName})"));
            }
            /*else
            {
                app.UseHsts();
            }*/

            app.UseMiddleware(typeof(ExceptionMiddlewareExtensions));
            app.UseStaticFiles(new StaticFileOptions()
            {
                OnPrepareResponse = ctx => {
                    ctx.Context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                    ctx.Context.Response.Headers.Add("Access-Control-Allow-Headers",
                      "Origin, X-Requested-With, Content-Type, Accept");
                },
            });


            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), 
            // specifying the Swagger JSON endpoint.
            /*if (env.IsStaging())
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
            }*/

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("CORS");
            app.UseAuthorization();
            app.UseAuthentication();

            app.UseEndpoints(endpoints =>
            {
                // endpoints.MapHub<CrmHub>("/CrmHub"); //Signal R implementation
                endpoints.MapControllers();
            });
            // app.UseMvc();
        }
    }
}
