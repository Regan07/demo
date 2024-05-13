using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class TenantDbContextService : ITenantDbContextService
    {
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly string _connString;

        public TenantDbContextService(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ITenantProvider tenantProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            _connectionStringProvider = connectionStringProvider;

            string connectionStringId = _tenantProvider.GetConnectionStringId();

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();
            _connString = string.Format(connString, dbName);
        }

        public TenantDbContextService(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            Tenant tenant)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            string dbName = tenant.DBName;
            string connString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);// _configuration.GetConnectionString("DatabaseConnString");
            _connString = string.Format(connString, dbName);
        }

        public EFDBContext GetTenantDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<EFDBContext>();
            optionsBuilder.UseSqlServer(_connString);

            var dbContext = new EFDBContext(_connString);
            dbContext.ChangeTracker.LazyLoadingEnabled = false;

            dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            dbContext.ChangeTracker.AutoDetectChangesEnabled = false;

            return dbContext;
        }
    }
}
