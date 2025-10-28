using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using NuGet.Packaging.Signing;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class TimerRecurringJobServices : ITimerRecurringJobServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public TimerRecurringJobServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task CloseAllOpenTimerForAllTenants()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        ITimerServices timerServices = new TimerServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                        IDBRepository<Timer> timerRepository = new DBRepository<Timer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<TimeRange> timeRangeRepository = new DBRepository<TimeRange>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Hour> hourRepository = new DBRepository<Hour>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var openTimers = await timerRepository.GetMultiple(x => x.DateTimeStart != null && x.DateTimeEnd == null && x.Status == Constants.TIMER_STATUS_ACTIVE);

                        foreach (var timer in openTimers)
                        {
                            timer.DateTimeEnd = DateTime.Now;
                            timer.Status = Constants.TIMER_STATUS_INACTIVE;
                            await timerRepository.Update(timer);
                            await timerServices.LogHours(timeRangeRepository, hourRepository, timer, true); // Stopped by system
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"TimerHangfireServices: CloseAllOpenTimerForAllTenants() -> Error: {ex.Message}, {ex.ToString()}");
            }

        }
    }
}
