using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.ComponentModel.Design;
using System.Linq;
using System.Net;
//using Sentry; // core Sentry types
//using Avalia.Urdal.API.DigitoolSentry; // For LargePayloadTrimmer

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
                .UseStartup<Startup>();
        // .UseSentry(o =>
        //         {
        //             o.MaxBreadcrumbs = 25;
        //             o.TracesSampleRate = 0; // lower sampling to reduce scope objects
        //             o.EnableTracing = false;
        //             o.MaxRequestBodySize = Sentry.Extensibility.RequestSize.None; // avoid capturing full request bodies
        //             o.AttachStacktrace = false;
        //             o.SendDefaultPii = false;
        //             o.MaxQueueItems = 20; // cap internal background queue
        //             o.SetBeforeSend((@event, hint) =>
        //             {
        //                 LargePayloadTrimmer.Trim(@event);
        //                 return @event;
        //             });
        //         });
            
    }
}
