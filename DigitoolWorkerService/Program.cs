using DigitoolWorkerService;
using DigitoolWorkerService.Lib;
using Hangfire;
using Hangfire.SqlServer;
using NLog;
using NLog.Extensions.Logging;

var logger = LogManager.Setup()
    .LoadConfigurationFromFile("nlog.config")
    .GetCurrentClassLogger();

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders(); // Remove default providers
builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
builder.Logging.AddNLog(); // Add NLog

// Add Hangfire configuration
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(
        builder.Configuration["HangfireDatabaseConnection"],
        new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));

// Register Hangfire server
builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = Environment.ProcessorCount;
    options.Queues = new[] { HangfireQueue.InstantRentalJobQueue }; // Rental job that Need to run quickly
});

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = Environment.ProcessorCount;
    options.Queues = new[] { HangfireQueue.InstantAllOtherJobQueue }; // For all other jobs (Except Rental) need to run per every minute, Need to run quickly
});

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 2;
    options.Queues = new[] { HangfireQueue.SupplierInvoiceJobQueue }; // long running job
});


builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 2;
    options.Queues = new[] { HangfireQueue.DailyJobQueueName }; // long running job, that run only once in a day
});

builder.Services.AddScoped<JobScheduler>();
builder.Services.AddScoped<ITenantJobService, TenantJobService>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
