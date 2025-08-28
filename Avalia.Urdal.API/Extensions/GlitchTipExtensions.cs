using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sentry;
using Sentry.Extensibility;
using System;

namespace Avalia.Urdal.API.Extensions
{
    /// <summary>
    /// Extension methods for configuring GlitchTip (using Sentry SDK)
    /// </summary>
    public static class GlitchTipExtensions
    {
        public static IServiceCollection AddGlitchTip(this IServiceCollection services, IConfiguration configuration)
        {
            var glitchTipSection = configuration.GetSection("Sentry");
            
            if (glitchTipSection.Exists())
            {
                services.Configure<SentryOptions>(options =>
                {
                    var dsn = glitchTipSection["Dsn"];
                    if (!string.IsNullOrEmpty(dsn))
                    {
                        options.Dsn = dsn;
                    }

                    if (bool.TryParse(glitchTipSection["SendDefaultPii"], out bool sendPii))
                        options.SendDefaultPii = sendPii;

                    if (bool.TryParse(glitchTipSection["AttachStackTrace"], out bool attachStack))
                        options.AttachStacktrace = attachStack;

                    if (bool.TryParse(glitchTipSection["Debug"], out bool debug))
                        options.Debug = debug;

                    // Note: Some properties may vary depending on Sentry SDK version
                    // The core DSN, debug settings, and PII settings should work with GlitchTip
                    // MaxRequestBodySize property may not be available in this SDK version
                });
            }

            return services;
        }
    }
}
