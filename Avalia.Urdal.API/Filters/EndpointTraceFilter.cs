using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;
using Avalia.Urdal.API.Services.Interfaces;
using System.Diagnostics;
using System.Text;
using System.Security.Claims;
using System;
using System.Linq;
using System.Collections.Generic;
using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.API.Filters
{
    /// <summary>
    /// Lightweight endpoint tracing filter: captures method, route, duration, user, domain, and (truncated) action parameters
    /// and persists them as NDJSON events via the ITraceStore. Avoids request body reads and limits serialization size.
    /// </summary>
    public class EndpointTraceFilter : IAsyncActionFilter
    {
        private const int MaxParamValueLength = 256;          // per parameter value cap
        private const int MaxTotalParamsSerialized = 2048;    // cap total serialized param section
        private readonly ITraceStore _traceStore;

        public EndpointTraceFilter(ITraceStore traceStore)
        {
            _traceStore = traceStore;
        }

        public async System.Threading.Tasks.Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var path = context.HttpContext.Request.Path.Value ?? string.Empty;
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) || path.Equals("/health", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/api/traces", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/api/project-docs", StringComparison.OrdinalIgnoreCase))
            {
                await next();
                return;
            }

            var sw = ValueStopwatch.StartNew();
            var executedContext = await next();
            var elapsedMs = sw.GetElapsedMilliseconds();

            try
            {
                var http = context.HttpContext;
                var method = http.Request.Method;
                var host = http.Request.Host.Host;
                string domain = string.Empty;
                string username = string.Empty;
                try
                {
                    domain = context.HttpContext.User.FindFirst(BLL.Models.Constants.DOMAIN)?.Value;
                    username = context.HttpContext.User.FindFirst(BLL.Models.Constants.USERNAME)?.Value;
                }
                catch(Exception)
                {

                }
                string actionName = null;
                string controllerName = null;
                if (context.ActionDescriptor is ControllerActionDescriptor cad)
                {
                    actionName = cad.ActionName;
                    controllerName = cad.ControllerName;
                }

                var status = executedContext != null && executedContext.HttpContext != null && executedContext.HttpContext.Response != null
                    ? executedContext.HttpContext.Response.StatusCode
                    : 0;
                var paramSection = SerializePrimitiveParams(context.ActionArguments);

                // Classify performance bucket
                // string perf;
                // if (elapsedMs < 1000)
                //     perf = "fast";              // < 1s
                // else if (elapsedMs >= 2000 && elapsedMs < 4000)
                //     perf = "moderate";          // 2s - <4s
                // else if (elapsedMs >= 4000 && elapsedMs <= 10000)
                //     perf = "slow";              // 4s - 10s
                // else if (elapsedMs > 10000)
                //     perf = "very_slow";         // >10s
                // else
                //     perf = "between_fast_and_moderate"; // Handles 1s - <2s gap not specified by user buckets

                // Also append NDJSON event to trace store
                var traceEvent = new TraceEvent
                {
                    ts = DateTime.UtcNow,
                    method = method,
                    path = path,
                    ctrl = controllerName,
                    action = actionName,
                    status = status,
                    ms = (int)elapsedMs,
                  //  perf = perf,
                    domain = domain,
                    user = username,
                    traceId = context.HttpContext.TraceIdentifier,
                    @params = paramSection
                };
                await _traceStore.AppendAsync(traceEvent, context.HttpContext.RequestAborted);
            }
            catch (Exception)
            {
                // Swallow tracing failures to avoid impacting the request path
            }
        }

        // Only include primitive-like route/query/body simple params: string & numeric & bool & Date/DateTimeOffset.
        // Skips complex objects to avoid heavy serialization cost.
        private static string SerializePrimitiveParams(IDictionary<string, object> args)
        {
            if (args == null || args.Count == 0) return "{}";
            int skipped = 0;
            var sb = new StringBuilder();
            sb.Append('{');
            bool first = true;
            foreach (var kv in args)
            {
                if (!IsAllowedPrimitive(kv.Value)) { skipped++; continue; }
                if (!first) sb.Append(';');
                first = false;
                sb.Append(kv.Key).Append('=');
                sb.Append(FormatPrimitive(kv.Value));
                if (sb.Length > MaxTotalParamsSerialized) { sb.Append(";...TRUNC"); break; }
            }
            if (skipped > 0)
            {
                if (!first) sb.Append(';');
                sb.Append("skippedComplex=").Append(skipped);
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static bool IsAllowedPrimitive(object v)
        {
            if (v == null) return true;
            return v is string || v is int || v is long || v is short || v is byte || v is double || v is float || v is decimal || v is bool || v is DateTime || v is DateTimeOffset;
        }

    private static string FormatPrimitive(object v)
        {
            if (v == null) return "null";
            if (v is string) return Truncate(Escape((string)v));
            if (v is DateTime) return ((DateTime)v).ToString("o");
            if (v is DateTimeOffset) return ((DateTimeOffset)v).ToString("o");
            // numeric/bool -> ToString
            return v.ToString();
        }
    private static string Truncate(string s) => s.Length <= MaxParamValueLength ? s : s.Substring(0, MaxParamValueLength) + "...";
    private static string Escape(string s) => s == null ? string.Empty : s.Replace('\n', ' ').Replace('\r', ' ').Replace('|', ' ');
        private struct ValueStopwatch
        {
            private static readonly double TimestampToMilliseconds = 1000.0 / (double)Stopwatch.Frequency;
            private long _start;
            private ValueStopwatch(long start) { _start = start; }
            public static ValueStopwatch StartNew() { return new ValueStopwatch(Stopwatch.GetTimestamp()); }
            public long GetElapsedMilliseconds()
            {
                if (_start == 0) return 0;
                var delta = Stopwatch.GetTimestamp() - _start;
                return (long)(delta * TimestampToMilliseconds);
            }
        }
    }
}
