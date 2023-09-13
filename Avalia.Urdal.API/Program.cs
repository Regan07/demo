using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.ComponentModel.Design;
using System.Net;

namespace Avalia.Urdal.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //NewRelic.Api.Agent.NewRelic.StartAgent();
            CreateWebHostBuilder(args).Build().Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
                .UseStartup<Startup>().UseSentry();
            
    }
}
