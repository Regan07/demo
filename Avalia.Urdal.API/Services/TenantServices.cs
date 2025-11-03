using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using DbUp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using System.Data.SqlClient;

namespace Avalia.Urdal.API.Services
{
    public class TenantServices : ITenantServices
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IMapper _mapper;
        private readonly ILoggerManager _logger;
        private readonly IChecklistApiServices _checklistApiServices;

        public TenantServices(
            IWebHostEnvironment hostingEnvironment,
            IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IMapper mapper,
            ILoggerManager logger,
            IChecklistApiServices checklistApiServices)
        {
            _hostingEnvironment = hostingEnvironment;
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _logger = logger;
            _checklistApiServices = checklistApiServices;
        }

        public async Task<Tenant> CreateNew(TenantViewModel model)
        {
            var tenant = _mapper.Map<Tenant>(model);

            //set the server , //doing this temporarily, need to change this approach later.
            tenant.ConnectionString = "server2";

            //construct the dbname
            string dbNamePrefix = _configuration["DBNamePrefix"];
            var dbName = $"{dbNamePrefix}{tenant.CustomerSubDomain}";
            dbName = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(dbName);
            dbName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(dbName);

            var domain = tenant.CustomerSubDomain;
            domain = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(domain);
            domain = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(domain);

            tenant.Domain = domain;
            tenant.DBName = dbName;

            var existingTenants = await _tenantsRepository.GetAll();

            if (existingTenants.Any(x => x.CustomerSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower()))
            {
                throw new Exception("Tenant with same domain exist!");
            }

            if (existingTenants.Any(x => x.Domain.ToLower() == tenant.Domain.ToLower()))
            {
                throw new Exception("Tenant with same domain exist!");
            }

            if (existingTenants.Any(x => x.DBName.ToLower() == tenant.DBName.ToLower()))
            {
                throw new Exception("Tenant with same dbname exist!");
            }

            tenant.IsActive = true;

            var newObj = await _tenantsRepository.Add(tenant);

            //create the DB
            await Task.Run(() => ExecuteMigrations(tenant));

            //enable integrations
            if (model.EnabledIntegrations != null && model.EnabledIntegrations.Any())
            {
                IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var record = await enabledIntegrationRepo.GetSingle(x => x.Id != 0);

                if (record == null)
                {
                    record = new EnabledIntegration();
                    record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                    await enabledIntegrationRepo.Add(record);
                }
                else
                {
                    record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                    await enabledIntegrationRepo.Update(record);
                }
            }

            //set mail sending to false, according to #24897
            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
            if (systemConfig != null)
            { 
                systemConfig.AllowMailSending = false;
                await systemConfigRepo.Update(systemConfig);
            }

            // Create checklist api tenant for this tenant
            await CreateChecklistTenant(newObj);

            return newObj;
        }

        public async Task<Tenant> CloneNewTenant(CloneNewTenantModel model)
        {
            //if(!File.Exists(model.SourceBackupPath))
            //{
            //    throw new Exception("The source backup is not found!");
            //}

            Tenant tenant = new Tenant();
            tenant.Name = model.Name;
            tenant.CustomerDomain = model.CustomerDomain;
            tenant.CustomerSubDomain = model.CustomerSubDomain;
            tenant.IsActive = true;

            //set the server , //doing this temporarily, need to change this approach later.
            tenant.ConnectionString = "server2";

            //construct the dbname
            string dbNamePrefix = _configuration["DBNamePrefix"];
            var dbName = $"{dbNamePrefix}{tenant.CustomerSubDomain}";
            dbName = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(dbName);
            dbName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(dbName);

            var domain = tenant.CustomerSubDomain;
            domain = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(domain);
            domain = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(domain);

            tenant.Domain = domain;
            tenant.DBName = dbName;

            var existingTenants = await _tenantsRepository.GetAll();

            //make sure the source domain exists
            if(!existingTenants.Any(x => x.Domain.ToLower().Equals(model.SourceTenantDomain.ToLower())))
            {
                throw new Exception("The source domain is not found!");
            }

            if (existingTenants.Any(x => x.CustomerSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower()))
            {
                throw new Exception("Tenant with same domain exist!");
            }

            if (existingTenants.Any(x => x.Domain.ToLower() == tenant.Domain.ToLower()))
            {
                throw new Exception("Tenant with same domain exist!");
            }

            if (existingTenants.Any(x => x.DBName.ToLower() == tenant.DBName.ToLower()))
            {
                throw new Exception("Tenant with same dbname exist!");
            }

            tenant.IsActive = true;

            //make the backup of the db
            string connectionString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);
            connectionString = String.Format(connectionString, "master");//this must be master database
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                var builder = new SqlConnectionStringBuilder(connectionString);

                // Extract the server instance name, username, and password
                string serverInstanceName = builder.DataSource;
                string username = builder.IntegratedSecurity ? null : builder.UserID;  // Null if using Integrated Security
                string password = builder.IntegratedSecurity ? null : builder.Password;

                // Initialize SqlConnectionInfo
                SqlConnectionInfo connectionInfo;

                if (builder.IntegratedSecurity)
                {
                    // Use Windows Authentication (Integrated Security)
                    connectionInfo = new SqlConnectionInfo(serverInstanceName);
                    connectionInfo.UseIntegratedSecurity = true;
                }
                else
                {
                    // Use SQL Server Authentication
                    connectionInfo = new SqlConnectionInfo(serverInstanceName, username, password);
                }

                ServerConnection serverConnection = new ServerConnection(connectionInfo);
                Server server = new Server(serverConnection);
                SqlHelper.RestoreDatabase(server, tenant.DBName, model.SourceBackupPath);
            }

            var newObj = await _tenantsRepository.Add(tenant);

            //run migration
            await Task.Run(() => ExecuteMigrations(newObj));

            //Cleanup the tables
            var queryFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "QueriesForCleanupDuringCloningNewTenant.txt");
            var allQueries = File.ReadAllLines(queryFilePath);
            DBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, newObj);
            if(allQueries != null && allQueries.Any())
            {
                foreach(var query in allQueries)
                {
                    if(!string.IsNullOrEmpty(query) && !string.IsNullOrWhiteSpace(query))
                    {
                        await dBProcedureRepository.ExecuteCustomScript<object>(query, new Dapper.DynamicParameters());
                    }
                }
            }

            //set mail sending to false, according to #24897
            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, newObj);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
            if (systemConfig != null)
            {
                systemConfig.AllowMailSending = false;
                await systemConfigRepo.Update(systemConfig);
            }

            // Create checklist api tenant for this tenant
            await CreateChecklistTenant(newObj);

            return newObj;
        }

        public void ExecuteMigrations(Tenant tenant)
        {
            try
            {
                string dbName = tenant.DBName;
                string scriptsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "Migrations");

                string connectionString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);
                connectionString = String.Format(connectionString, dbName);
                {
                    //do DB migration here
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
                        //if (!result.Successful)
                        //{
                        //    _errorTrackerService.LogError(result.Error.Message, "IsUpgradeRequired", ErrorPriority.Severe);
                        //    //check error
                        //    //result.Error
                        //}
                    }
                }
                string languageMigrationsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "LanguageMigrations");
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
                        //if (!result.Successful)
                        //{
                        //    _errorTrackerService.LogError(result.Error.Message, $"IsUpgradeRequired - Lang - Tenant : {tenant.Domain}", ErrorPriority.Severe);
                        //    //check error
                        //    //result.Error
                        //}
                    }
                }
            }
            catch(Exception ex)
            {
                //log the error with tenant infor with _logger
                _logger.LogError($"Error in ExecuteMigrations - Tenant : {tenant.DBName}, Error: {ex.ToString}");
            }
        }

        public void ExecuteMigrationsOnAdminDB()
        {
            try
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
                            // _errorTrackerService.LogError(result.Error.Message, "IsUpgradeRequired", ErrorPriority.Severe);
                            //check error
                            //result.Error
                        }
                    }
                }

                string languageMigrationsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "LanguageMigrations");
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
                            // _errorTrackerService.LogError(result.Error.Message, "IsUpgradeRequired - Lang", ErrorPriority.Severe);
                            //check error
                            //result.Error
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                //log the error with tenant infor with _logger
                _logger.LogError($"Error in AdminDB ExecuteMigrations -Error: {ex.ToString}");
            }    
        }

        public async Task<bool> CreateChecklistTenant(Tenant tenant)
        {
            bool tenantCreated = false;
            ChecklistApiTenant checklistApiTenant = new ChecklistApiTenant();
            string dbNamePrefix = _configuration["ChecklistTenantDBNamePrefix"];
            string envName = _configuration["DBNamePrefix"];
            var dbName = $"{dbNamePrefix}{envName}{tenant.Domain}";
            dbName = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(dbName);
            dbName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(dbName);

            checklistApiTenant.DBName = dbName;
            checklistApiTenant.Domain = tenant.Domain;
            checklistApiTenant.IsActive = true;
            var checklistTenant = await _checklistApiServices.CreateChecklistTenant(checklistApiTenant);
            if (checklistTenant != null)
            {
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                ChecklistApiSetting checklistApiSetting = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);
                if(checklistApiSetting != null)
                {
                    checklistApiSetting.AccessToken = checklistTenant.AccessToken;
                    await _checklistApiConfigRepo.Update(checklistApiSetting);
                }
                else
                {
                    checklistApiSetting = new ChecklistApiSetting();
                    checklistApiSetting.AccessToken = checklistTenant.AccessToken;
                    await _checklistApiConfigRepo.Add(checklistApiSetting);
                }
                
                tenantCreated = true;
            }
            return tenantCreated;
        }
    }
}
