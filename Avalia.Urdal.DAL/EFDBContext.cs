using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class EFDBContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly string _connString;

       // private readonly DbContextOptions<EFDBContext> _options;

        public EFDBContext(string connString)//IConfiguration configuration,
            //ITenantProvider tenantProvider
        {
            //    _configuration = configuration;
            //    _tenantProvider = tenantProvider;
            //    string connString = _configuration.GetConnectionString("DatabaseConnString");
            //    string dbName = _tenantProvider.GetDBName();
            _connString = connString;

            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            ChangeTracker.AutoDetectChangesEnabled = false;

            ChangeTracker.LazyLoadingEnabled = false;
        }

        // Override the OnConfiguring method to set the connection string
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connString);

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Use reflection to find all entity types
            var entityTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => !t.IsAbstract && !t.IsGenericType);

            var modelTypes = entityTypes.Where(t => t.Namespace == "Avalia.Urdal.DAL.Models" && !t.IsAbstract);

            // Iterate over entity types and dynamically configure them
            foreach (var entityType in modelTypes)
            {
                modelBuilder.Entity(entityType);
            }
        }

        //public DbSet<Customer> Customers { get; set; }
        //public DbSet<Customer> Customers { get; set; }
    }
}
