using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DigitoolService.Lib.DAL
{
    public class EFDBContext : DbContext
    {

        private readonly string _connString;
        public EFDBContext(string connString)
        {
            _connString = connString;
        }

        // Override the OnConfiguring method to set the connection string
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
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

            var modelTypes = entityTypes.Where(t => t.Namespace == "DigitoolService.Lib.DAL.Models" && !t.IsAbstract);

            // Iterate over entity types and dynamically configure them
            foreach (var entityType in modelTypes)
            {
                modelBuilder.Entity(entityType);
            }
        }
    }
}
