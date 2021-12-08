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
        private readonly IHostingEnvironment _hostingEnvironment;

        public DBMigrationFilter(IConfiguration configuration,
            IHostingEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            string scriptsPath = Path.Combine(Directory.GetParent(_hostingEnvironment.WebRootPath).FullName, "Migrations");
            string connectionString = _configuration.GetConnectionString("DatabaseConnString");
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
                var result=   upgrader.PerformUpgrade();
                if (!result.Successful)
                {
                    //check error
                    //result.Error
                }
            }
            return next;
        }
    }
}
