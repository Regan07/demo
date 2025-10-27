# Dedicated Pagination Server Setup Guide

## Overview

This setup uses **two Hangfire servers** to ensure pagination view updates are never delayed:

1. **Server 1 (Main Server)** - Processes all "default" queue jobs (SharePoint sync, emails, reports, etc.)
2. **Server 2 (Pagination Server)** - Dedicated ONLY to "pagination" queue jobs (Order, Customer, Offer, Product, Equipment pagination updates)

---

## Architecture

```
┌─────────────────────────────────────────────────────┐
│ Server 1: Main Application Server                   │
│ ├─ Processes: "default" queue ONLY                  │
│ ├─ Workers: 20                                       │
│ └─ Jobs:                                             │
│    ├─ SharePoint sync                                │
│    ├─ Email sending                                  │
│    ├─ Report generation                              │
│    ├─ Token renewal                                  │
│    └─ Other background tasks                         │
└─────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────┐
│ Server 2: Dedicated Pagination Server ⚡             │
│ ├─ Processes: "pagination" queue ONLY               │
│ ├─ Workers: 5-10 (lightweight, fast jobs)           │
│ └─ Jobs:                                             │
│    ├─ Order pagination updates                       │
│    ├─ Customer pagination updates                    │
│    ├─ Offer pagination updates                       │
│    ├─ Product pagination updates                     │
│    └─ Equipment pagination updates                   │
└─────────────────────────────────────────────────────┘
```

---

## Server 1 Configuration (Main Server)

### In your main API's Startup.cs or Program.cs:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    // ... other services ...

    // Configure Hangfire to use SQL Server storage
    services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(Configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));

    // Add Hangfire server - ONLY processes "default" queue
    services.AddHangfireServer(options =>
    {
        options.ServerName = "MainServer";
        options.WorkerCount = 20; // Adjust based on your workload
        options.Queues = new[] { "default" }; // ⭐ ONLY process default queue
        options.SchedulePollingInterval = TimeSpan.FromSeconds(15);
    });
}

public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    // ... other middleware ...

    // Hangfire Dashboard
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAuthorizationFilter() }
    });
}
```

---

## Server 2 Configuration (Dedicated Pagination Server)

You have **two options** for Server 2:

### Option A: Separate Console Application (Recommended)

Create a new console app project: `Avalia.Urdal.PaginationServer`

**Program.cs:**

```csharp
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace Avalia.Urdal.PaginationServer
{
    class Program
    {
        static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false);
                    config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true);
                })
                .ConfigureServices((context, services) =>
                {
                    var configuration = context.Configuration;

                    // Configure Hangfire with same storage as main server
                    GlobalConfiguration.Configuration
                        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                        .UseSimpleAssemblyNameTypeSerializer()
                        .UseRecommendedSerializerSettings()
                        .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
                        {
                            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                            QueuePollInterval = TimeSpan.Zero,
                            UseRecommendedIsolationLevel = true,
                            DisableGlobalLocks = true
                        });

                    // Add Hangfire server - ONLY processes "pagination" queue
                    services.AddHangfireServer(options =>
                    {
                        options.ServerName = "PaginationServer";
                        options.WorkerCount = 10; // Pagination jobs are fast, don't need many workers
                        options.Queues = new[] { "pagination" }; // ⭐ ONLY process pagination queue
                        options.SchedulePollingInterval = TimeSpan.FromSeconds(1); // Poll very frequently (fast response)
                        options.ServerTimeout = TimeSpan.FromMinutes(1);
                        options.ServerCheckInterval = TimeSpan.FromSeconds(30);
                    });

                    Console.WriteLine("✅ Pagination Server started!");
                    Console.WriteLine("📊 Processing 'pagination' queue only");
                    Console.WriteLine("👷 Workers: 10");
                    Console.WriteLine("⏱️  Poll interval: 1 second");
                });
    }
}
```

**appsettings.json:**

```json
{
  "ConnectionStrings": {
    "HangfireConnection": "Server=YOUR_SQL_SERVER;Database=Hangfire;Integrated Security=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Hangfire": "Information"
    }
  }
}
```

**To run:**
```bash
cd Avalia.Urdal.PaginationServer
dotnet run
```

---

### Option B: Add to Existing Worker Service

If you already have a worker service project, add this to its `Program.cs`:

```csharp
services.AddHangfireServer(options =>
{
    options.ServerName = "PaginationServer";
    options.WorkerCount = 10;
    options.Queues = new[] { "pagination" }; // ⭐ ONLY process pagination queue
    options.SchedulePollingInterval = TimeSpan.FromSeconds(1);
});
```

---

## Deployment

### Windows Service (Recommended for Production)

**Install as Windows Service:**

```powershell
# Build the pagination server
dotnet publish -c Release -o C:\PaginationServer

# Install as Windows service
sc create "UrdalPaginationServer" binPath="C:\PaginationServer\Avalia.Urdal.PaginationServer.exe" start=auto
sc description "UrdalPaginationServer" "Dedicated Hangfire server for pagination view updates"
sc start "UrdalPaginationServer"
```

### Docker Container

**Dockerfile:**

```dockerfile
FROM mcr.microsoft.com/dotnet/runtime:6.0
WORKDIR /app
COPY publish/ .
ENTRYPOINT ["dotnet", "Avalia.Urdal.PaginationServer.dll"]
```

**docker-compose.yml:**

```yaml
version: '3.8'
services:
  pagination-server:
    build: .
    container_name: urdal-pagination-server
    restart: always
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    volumes:
      - ./appsettings.Production.json:/app/appsettings.Production.json:ro
```

---

## Monitoring

### Hangfire Dashboard

Both servers share the same Hangfire storage, so you can monitor all queues from one dashboard:

**Access dashboard at:** `https://your-api-url/hangfire`

You'll see:
- **Default queue** - Processed by Server 1 (Main Server)
- **Pagination queue** - Processed by Server 2 (Pagination Server)

### Key Metrics to Monitor

1. **Pagination Queue Length** - Should stay near zero (fast processing)
2. **Default Queue Length** - Can accumulate (not time-sensitive)
3. **Server 2 Worker Utilization** - Should be low (pagination is fast)
4. **Processing Time** - Pagination jobs: 2-5 seconds typical

---

## Benefits

### Before (Single Server):

```
Queue: [Job1] [Job2] ... [Job100] [PaginationJob] ← waits 30+ minutes
Customer saves order → Sees update after 30+ minutes ❌
```

### After (Dedicated Server):

```
Server 1 Queue (default): [Job1] [Job2] ... [Job100]
Server 2 Queue (pagination): [PaginationJob] ← processes immediately

Customer saves order → Sees update in 2-5 seconds ✅
```

### Performance Improvement:
- **Pagination latency:** 30 minutes → 5 seconds (360x faster!) 🚀
- **User experience:** Immediate view updates
- **System stability:** Heavy jobs don't block critical updates

---

## Troubleshooting

### Issue: Pagination jobs not being processed

**Check:**
1. Is Server 2 running? `sc query "UrdalPaginationServer"`
2. Is it connected to Hangfire? Check dashboard → Servers
3. Is it listening to "pagination" queue? Check server config

### Issue: Jobs still going to default queue

**Check:**
1. Code uses `new EnqueuedState("pagination")` not `Enqueue()`
2. Rebuild and redeploy DAL project

### Issue: Server 2 high CPU/memory

**Adjust:**
- Reduce worker count: `WorkerCount = 5`
- Increase poll interval: `SchedulePollingInterval = TimeSpan.FromSeconds(5)`

---

## Cost Estimation

### Server 2 Requirements (Minimal):
- **CPU:** 2 cores (pagination jobs are lightweight)
- **RAM:** 4 GB
- **Disk:** 10 GB
- **Cost:** ~$50-100/month (Azure VM B2s or AWS t3.small)

### Alternative: Run on same hardware as main server
- Just run as separate process/service
- Cost: $0 (uses existing infrastructure)

---

## Testing

### Test that pagination queue works:

```csharp
// In your API, trigger a pagination update
BackgroundJob.Enqueue("pagination", () => Console.WriteLine("Test pagination job"));

// Check Hangfire dashboard:
// - Job should appear in "pagination" queue
// - Should be processed by "PaginationServer"
// - Should complete in < 5 seconds
```

### Test during high load:

1. Queue 100 regular jobs to default queue
2. Trigger a pagination update
3. **Expected:** Pagination update completes immediately (< 5 sec)
4. **Verify:** Regular jobs continue processing in background

---

## Rollback Plan

If you need to rollback to single server:

1. Stop Server 2 (pagination server)
2. Update Server 1 config to process both queues:
   ```csharp
   options.Queues = new[] { "pagination", "default" };
   ```
3. Restart Server 1

All pagination jobs will be picked up by Server 1.

---

## Summary

✅ **Code changes:** All 5 pagination methods now enqueue to "pagination" queue
✅ **Server 1 config:** Process "default" queue only
✅ **Server 2 setup:** Dedicated to "pagination" queue with fast polling
✅ **Monitoring:** Single Hangfire dashboard for both servers
✅ **Result:** Pagination updates NEVER delayed, even during heavy load 🚀

---

**Questions or issues?** Check Hangfire dashboard or server logs for diagnostics.
