using Hangfire.Server;

namespace DigitoolWorkerService
{
    public class Worker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public Worker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var scheduler = scope.ServiceProvider.GetRequiredService<JobScheduler>();

            await scheduler.RegisterAllTenantJobsAsync();

            //delay forever (because jobs are scheduled now)
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
