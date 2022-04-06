using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{
    //public class AdvanceCronJob : CronJobService
    //{
    //    //private readonly ILogger<AdvanceCronJob> _logger;
    //    private readonly IManageNotificationsService _manageNotificationsService;
    //    private readonly IErrorTrackerService _errorTrackerService;
    //    public AdvanceCronJob(IScheduleConfig<AdvanceCronJob> config, IManageNotificationsService manageNotificationsService, IErrorTrackerService errorTrackerService)
    //        : base(config.CronExpression, config.TimeZoneInfo)
    //    {
    //        _manageNotificationsService = manageNotificationsService;
    //        _errorTrackerService = errorTrackerService;
    //    }

    //    public override Task StartAsync(CancellationToken cancellationToken)
    //    {
    //        // _logger.LogInformation("CronJob 1 starts.");
    //      //  _errorTrackerService.LogError("CronJob 1 starts.", "CronJob 1 starts.", ErrorPriority.Severe);
    //        return base.StartAsync(cancellationToken);
    //    }

    //    public override Task DoWork(CancellationToken cancellationToken)
    //    {
    //        //_logger.LogInformation($"{DateTime.Now:hh:mm:ss} CronJob 1 is working.");
    //        // Debug.WriteLine("Hello World");
    //       // _errorTrackerService.LogError("ReminderJob", "ReminderJob", ErrorPriority.Severe);
    //        // _logger.LogInformation($"{DateTime.Now:hh:mm:ss} CronJob 3 is working.");
    //        _manageNotificationsService.SetNotificationsInQueue();
    //        //   _manageNotificationsService.SendNotifications();
    //        Task.Factory.StartNew(() =>
    //        {
    //            _manageNotificationsService.SendNotifications();
    //        });
    //        return Task.CompletedTask;
    //    }

    //    public override Task StopAsync(CancellationToken cancellationToken)
    //    {
    //        //_logger.LogInformation("CronJob 1 is stopping.");
    //        _errorTrackerService.LogError("CronJob 1 is stopping.", "CronJob 1 is stopping.", ErrorPriority.Severe);
    //        return base.StopAsync(cancellationToken);
    //    }
    //}
}
