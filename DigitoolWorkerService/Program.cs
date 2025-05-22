using DigitoolWorkerService;
using DigitoolWorkerService.Lib;
using Hangfire;
using Hangfire.SqlServer;
using NLog;
using NLog.Extensions.Logging;

var logger = LogManager.Setup()
    .LoadConfigurationFromFile("nlog.config")
    .GetCurrentClassLogger();

var host = Host.CreateDefaultBuilder(args)
    .UseWindowsService()
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders(); // Remove default providers
        logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
        logging.AddNLog(); // Add NLog
    })
    .ConfigureServices((hostContext, services) =>
    {
        // Add Hangfire configuration
        services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(
                hostContext.Configuration["HangfireDatabaseConnection"],
                new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                }));

        // Register Hangfire server
        services.AddHangfireServer(options =>
        {
            options.WorkerCount = Environment.ProcessorCount;
            options.Queues = new[] { HangfireQueue.InstantRentalJobQueue }; // Rental job that Need to run quickly
        });

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = Environment.ProcessorCount;
            options.Queues = new[] { HangfireQueue.InstantAllOtherJobQueue }; // For all other jobs (Except Rental) need to run per every minute, Need to run quickly
        });

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = 2;
            options.Queues = new[] { HangfireQueue.SupplierInvoiceJobQueue }; // long running job
        });


        services.AddHangfireServer(options =>
        {
            options.WorkerCount = 2;
            options.Queues = new[] { HangfireQueue.DailyJobQueueName }; // long running job, that run only once in a day
        });

        services.AddScoped<JobScheduler>();
        services.AddScoped<ITenantJobService, TenantJobService>();

        services.AddHostedService<Worker>();

    })
    .Build();

await host.RunAsync();
