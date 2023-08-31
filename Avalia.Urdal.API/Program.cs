using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.ComponentModel.Design;
using System.Net;
using Microsoft.AspNetCore.Server.Kestrel.Https;

namespace Avalia.Urdal.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateWebHostBuilder(args).ConfigureKestrel(
                    (context, options) => {
                        options.Listen(IPAddress.Any, 44315, listenOptions =>
                        {
                            // Use HTTP/3
                            listenOptions.Protocols = HttpProtocols.Http2;
                            listenOptions.UseHttps();
                        });
                    }
                ).Build()
                .Run();
        }

        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
                .UseStartup<Startup>().UseSentry();
            
    }
}
