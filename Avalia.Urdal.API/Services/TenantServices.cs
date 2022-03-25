using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using DbUp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;

namespace Avalia.Urdal.API.Services
{
    public class TenantServices : ITenantServices
    {
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        public TenantServices(
            IHostingEnvironment hostingEnvironment,
            IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
        }

        public Tenant CreateNew(Tenant tenant)
        {
            //construct the dbname
            string dbNamePrefix = _configuration["DBNamePrefix"];
            var dbName = $"{dbNamePrefix}_{tenant.CustomerDomain}_{tenant.Name}";
            dbName = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(dbName);
            dbName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(dbName);

            var domain = tenant.CustomerDomain;
            domain = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(domain);
            domain = CommonHelper.ReplaceAllWhiteSpacesWithUnderscore(domain);

            tenant.Domain = domain;
            tenant.DBName = dbName;

            var existingTenants = _tenantsRepository.GetAll();
            if (existingTenants.Any(x => x.Domain.ToLower() == tenant.Domain.ToLower()))
            {
                throw new Exception("Tenant with same domain exist!");
            }

            if (existingTenants.Any(x => x.DBName.ToLower() == tenant.DBName.ToLower()))
            {
                throw new Exception("Tenant with same dbname exist!");
            }

            tenant.IsActive = true;

            var newObj = _tenantsRepository.Add(tenant);

            //create the DB
            createTheTenantDB(tenant.DBName);

            return newObj;
        }

        private void createTheTenantDB(string dbName)
        {
            string scriptsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "Migrations");

            string connectionString = _configuration.GetConnectionString("DatabaseConnString");
            connectionString = String.Format(connectionString, dbName);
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

    }
}
