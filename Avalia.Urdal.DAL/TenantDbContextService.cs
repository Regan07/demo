using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class TenantDbContextService : ITenantDbContextService
    {
        // Cache DbContextOptions per connection string so EF Core reuses the same internal
        // service provider (and its compiled query cache) instead of creating a new one per call.
        // Without this, EF Core allocates a new internal IServiceProvider on every GetTenantDbContext()
        // call, causing unbounded memory growth (the "balloon" effect).
        // Lazy<T> ensures the factory runs exactly once per key even under concurrent first-access
        // (ConcurrentDictionary.GetOrAdd can call the factory multiple times under race conditions
        // without Lazy — whichever wins the race is stored, the rest are discarded but still execute).
        private static readonly ConcurrentDictionary<string, Lazy<DbContextOptions<EFDBContext>>> _optionsCache
            = new ConcurrentDictionary<string, Lazy<DbContextOptions<EFDBContext>>>();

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

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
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
            string connString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);
            _connString = string.Format(connString, dbName);
        }

        public EFDBContext GetTenantDbContext()
        {
            // GetOrAdd stores a Lazy<T> so the factory (which builds EF Core's internal service
            // provider) is guaranteed to run exactly once per tenant, even when multiple threads
            // hit GetOrAdd simultaneously for the same key on first access.
            var lazyOptions = _optionsCache.GetOrAdd(_connString, cs =>
                new Lazy<DbContextOptions<EFDBContext>>(() =>
                    new DbContextOptionsBuilder<EFDBContext>()
                        .UseSqlServer(cs)
                        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                        .Options));

            var dbContext = new EFDBContext(lazyOptions.Value);
            dbContext.ChangeTracker.LazyLoadingEnabled = false;
            dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            dbContext.ChangeTracker.AutoDetectChangesEnabled = false;

            return dbContext;
        }
    }
}
