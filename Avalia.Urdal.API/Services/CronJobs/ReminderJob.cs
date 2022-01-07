using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{
    // [DisallowConcurrentExecution]
    public class ReminderJob : BackgroundService
    {
        private readonly IManageNotificationsService _manageNotificationsService;
        private readonly IErrorTrackerService _errorTrackerService;
        public ReminderJob(IManageNotificationsService manageNotificationsService, IErrorTrackerService errorTrackerService) 
        {
            _manageNotificationsService = manageNotificationsService;
            _errorTrackerService = errorTrackerService;
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Debug.WriteLine("Hello World");
                  _errorTrackerService.LogError("ReminderJob", "ReminderJob", ErrorPriority.Severe);
                  // _logger.LogInformation($"{DateTime.Now:hh:mm:ss} CronJob 3 is working.");
                    _manageNotificationsService.SetNotificationsInQueue();
                    _manageNotificationsService.SendNotifications();
                  await Task.Delay((int)TimeSpanUtil.ConvertMinutesToMilliseconds(5), stoppingToken);
            }
        }

         

        //public Task Execute(IJobExecutionContext context)
        //{
        //    _manageNotificationsService.SetNotificationsInQueue();

        //    Task.Factory.StartNew(() =>
        //    {
        //        _manageNotificationsService.SendNotifications();
        //    });
        //    return Task.CompletedTask;
        //    // throw new System.NotImplementedException();
        //}



    }
}
