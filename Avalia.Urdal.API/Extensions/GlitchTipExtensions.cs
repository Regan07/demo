using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
        public static IServiceCollection AddGlitchTip(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment = null)
        {
            // Skip GlitchTip configuration in Development environment
            if (environment?.IsDevelopment() == true)
            {
                return services;
            }

            var glitchTipSection = configuration.GetSection("Sentry");
            
            if (glitchTipSection.Exists())
            {
                var dsn = glitchTipSection["Dsn"];
                
                // Skip if DSN is empty or null (allows disabling via config)
                if (string.IsNullOrEmpty(dsn))
                {
                    return services;
                }

                services.Configure<SentryOptions>(options =>
                {
                    options.Dsn = dsn;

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
