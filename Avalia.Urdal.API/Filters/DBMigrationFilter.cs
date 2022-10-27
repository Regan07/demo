using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using DbUp;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Filters
{
    public class DBMigrationFilter : IStartupFilter
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly ILoggerManager _logger;
        public DBMigrationFilter(IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment, IErrorTrackerService errorTrackerService,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _errorTrackerService = errorTrackerService;
            _logger = logger;
        }

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            string languageMigrationsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "LanguageMigrations");
            {
                //do migration for the admin table
                string scriptsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "AdminMigrations");
                string connectionString = _configuration.GetConnectionString("AdminConnString");
                //do DB migration here
                {

                    EnsureDatabase.For.SqlDatabase(connectionString);
                    var upgrader =
                        DeployChanges.To
                            .SqlDatabase(connectionString)
                            .WithScriptsFromFileSystem(scriptsPath)
                            .LogToAutodetectedLog()
                            .Build();
                    if (upgrader.IsUpgradeRequired())
                    {
                        var result = upgrader.PerformUpgrade();
                        if (!result.Successful)
                        {
                            _errorTrackerService.LogError(result.Error.Message, "IsUpgradeRequired", ErrorPriority.Severe);
                            //check error
                            //result.Error
                        }
                    }
                }
                //do language migration
                {
                    EnsureDatabase.For.SqlDatabase(connectionString);
                    var upgrader =
                        DeployChanges.To
                            .SqlDatabase(connectionString)
                            .WithScriptsFromFileSystem(languageMigrationsPath)
                            .LogToAutodetectedLog()
                            .Build();
                    if (upgrader.IsUpgradeRequired())
                    {
                        var result = upgrader.PerformUpgrade();
                        if (!result.Successful)
                        {
                            _errorTrackerService.LogError(result.Error.Message, "IsUpgradeRequired - Lang", ErrorPriority.Severe);
                            //check error
                            //result.Error
                        }
                    }
                }
            }

            //migrate for all tenants
            {
                IAdminDBRepository<Tenant> tenantsRepository = new AdminDBRepository<Tenant>(_configuration); 

                var tenants = tenantsRepository.GetAll().Result;

                string scriptsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "Migrations");

                foreach (var tenant in tenants)
                {
                    try
                    {
                        string connectionString = _configuration.GetConnectionString("DatabaseConnString");
                        connectionString = String.Format(connectionString, tenant.DBName);
                        //do DB migration here
                        {
                            EnsureDatabase.For.SqlDatabase(connectionString);
                            var upgrader =
                                DeployChanges.To
                                    .SqlDatabase(connectionString)
                                    .WithScriptsFromFileSystem(scriptsPath)
                                    .LogToAutodetectedLog()
                                    .Build();
                            if (upgrader.IsUpgradeRequired())
                            {
                                var result = upgrader.PerformUpgrade();
                                if (!result.Successful)
                                {
                                    _errorTrackerService.LogError(result.Error.Message, $"IsUpgradeRequired - Tenant : {tenant.Domain}", ErrorPriority.Severe);
                                    //check error
                                    //result.Error
                                }
                            }
                        }

                        //do language migration
                        {
                            EnsureDatabase.For.SqlDatabase(connectionString);
                            var upgrader =
                                DeployChanges.To
                                    .SqlDatabase(connectionString)
                                    .WithScriptsFromFileSystem(languageMigrationsPath)
                                    .LogToAutodetectedLog()
                                    .Build();
                            if (upgrader.IsUpgradeRequired())
                            {
                                var result = upgrader.PerformUpgrade();
                                if (!result.Successful)
                                {
                                    _errorTrackerService.LogError(result.Error.Message, $"IsUpgradeRequired - Lang - Tenant : {tenant.Domain}", ErrorPriority.Severe);
                                    //check error
                                    //result.Error
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Tenant : {tenant.Domain}, error : {ex.ToString()}");
                    }
                }
            }
            
            return next;
        }
    }
}
