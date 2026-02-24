using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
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
        private readonly string _connString;

        private static readonly ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddNLog();
        });

        public EFDBContext(string connString)
        {
            _connString = connString;
        }

        // Constructor used by TenantDbContextService with cached DbContextOptions.
        // Sharing the same options instance across calls lets EF Core reuse its internal
        // service provider (and compiled query cache) instead of creating a new one each time.
        public EFDBContext(DbContextOptions<EFDBContext> options) : base(options)
        {
            _connString = null; // not needed when options are provided
        }

        // Override the OnConfiguring method to set the connection string
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Skip configuration when options were already provided via constructor
            // (i.e. the cached-options path in TenantDbContextService).
            // Calling UseSqlServer again here would create a new internal service provider.
            if (optionsBuilder.IsConfigured)
            {
                base.OnConfiguring(optionsBuilder);
                return;
            }

            optionsBuilder.UseSqlServer(_connString);

            //// Create a logger factory
            //var loggerFactory = LoggerFactory.Create(builder =>
            //{
            //    builder.AddNLog()
            //        .AddFilter(DbLoggerCategory.Database.Command.Name, LogLevel.Information)
            //        ;
            //});

            // Configure the DbContext to use the logger factory
           // optionsBuilder.UseLoggerFactory(loggerFactory); //disabling the logging for now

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
    }
}
