using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CronJobs.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs
{
    public class ReminderJobV1 : IHostedService, IDisposable
    {
        private Timer _timer;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        public ReminderJobV1(
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IErrorTrackerService errorTrackerService)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _tenantsRepository = new AdminDBRepository<Tenant>(_configuration.GetConnectionString("AdminConnString"));
            _errorTrackerService = errorTrackerService;
            
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoJob, null,0, (int)TimeSpanUtil.ConvertMinutesToMilliseconds(30));//the job will be called again after 30 mins
            return Task.CompletedTask;
        }
        async void DoJob(object state)
        {
            var allTenants = await _tenantsRepository.GetMultiple(x =>x.IsActive != null && (bool)x.IsActive);

            foreach (var tenant in allTenants)
            {
                IManageNotificationsService _manageNotificationsService = new ManageNotificationsService(_errorTrackerService, _smtpConfiguration, _configuration, tenant.DBName);
                //  Console.WriteLine(DateTime.Now.ToString() + " Task start");
                // Debug.WriteLine("Hello World");
                //_errorTrackerService.LogError("Reminder Job is Working Fine", "Reminder Job is Working Fine", ErrorPriority.Log);
                _manageNotificationsService.SetNotificationsInQueue();
                await Task.Factory.StartNew(() =>
                {
                    _manageNotificationsService.SendNotifications();
                });
                //Console.WriteLine(DateTime.Now.ToString() + " Task completed");
                Thread.Sleep((int)TimeSpanUtil.ConvertSecondsToMilliseconds(5));//sleep for 5 secs before going to next tenant
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            //The amount of time to delay before the invoking the callback method specified when the Timer was constructed,
            //in milliseconds.Specify Infinite to prevent the timer from restarting.Specify zero (0) to restart the timer immediately.
             _timer?.Change(Timeout.Infinite,0);
           // _timer?.Dispose();
           // _errorTrackerService.LogError("Reminder Job is Stop", "Reminder Job is Stop", ErrorPriority.Severe);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
