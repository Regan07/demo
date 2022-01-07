using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{
    public class ReminderJobV1 : IHostedService
    {
        private Timer _timer;
        private readonly IManageNotificationsService _manageNotificationsService;
        private readonly IErrorTrackerService _errorTrackerService;
        public ReminderJobV1(IManageNotificationsService manageNotificationsService, IErrorTrackerService errorTrackerService)
        {
            _manageNotificationsService = manageNotificationsService;
            _errorTrackerService = errorTrackerService;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoJob, null,0, (int)TimeSpanUtil.ConvertMinutesToMilliseconds(60));
            return Task.CompletedTask;
        }
        void DoJob(object state)
        {
            Console.WriteLine(DateTime.Now.ToString() + " Task start");
            // Debug.WriteLine("Hello World");
            _errorTrackerService.LogError("Reminder Job is Working Fine", "Reminder Job is Working Fine", ErrorPriority.Log);
            _manageNotificationsService.SetNotificationsInQueue();
            Task.Factory.StartNew(() =>
            {
                _manageNotificationsService.SendNotifications();
            });
            Console.WriteLine(DateTime.Now.ToString() + " Task completed");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite,0);
            _errorTrackerService.LogError("Reminder Job is Stop", "Reminder Job is Stop", ErrorPriority.Severe);
            return Task.CompletedTask;
        }
    }
}
