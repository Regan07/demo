using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Azure.Storage.Files.Shares;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml;
using PdfSharp.Pdf.Content.Objects;
using ProcessDrive.Libs.PDOData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class TimerServices : ITimerServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        private readonly IDBRepository<Timer> _timerRepository;
        private readonly IDBRepository<TimeRange> _timeRangeRepository;
        private readonly IDBRepository<Hour> _hourRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;

        public TimerServices(
            IConfiguration configuration,
            IDBRepository<Timer> timerRepository,
            IDBRepository<TimeRange> timeRangeRepository,
            IDBRepository<Hour> hourRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository
        )
        {
            _configuration = configuration;
            _timerRepository = timerRepository;
            _timeRangeRepository = timeRangeRepository;
            _hourRepository = hourRepository;
            _systemConfigRepository = systemConfigRepository;
        }

        public TimerServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            Tenant tenant
        )
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _timerRepository = new DBRepository<Timer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _timeRangeRepository = new DBRepository<TimeRange>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant); ;
            _hourRepository = new DBRepository<Hour>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant); ;
            _systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant); ;
        }

        public async Task<Timer> HaveActiveTimer(int userId)
        {
            var obj = await _timerRepository.GetSingle(t => t.UserId == userId && t.Status == Constants.TIMER_STATUS_ACTIVE);
            return obj;
        }

        public async Task<Timer> ToggleTimer(int moduleId, int recordId, int userId, bool stoppedBySystem, int? workTypeId = null)
        {
            var activeTimerObj = await HaveActiveTimer(userId);

            if (activeTimerObj == null)
            {
                var timerObj = new Timer();
                timerObj.ModuleId = moduleId;
                timerObj.RecordId = recordId;
                timerObj.UserId = userId;
                timerObj.DateTimeStart = DateTime.Now;
                timerObj.Status = Constants.TIMER_STATUS_ACTIVE;
                return await _timerRepository.Add(timerObj);
            }
            else
            {
                activeTimerObj.DateTimeEnd = DateTime.Now;
                activeTimerObj.Status = Constants.TIMER_STATUS_INACTIVE;
                var obj = await _timerRepository.Update(activeTimerObj);
                await LogHours(_timeRangeRepository, _hourRepository, obj, stoppedBySystem, workTypeId);
                return obj;
            }
        }

        public async Task<bool> LogHours(IDBRepository<TimeRange> timeRangeRepository, IDBRepository<Hour> hourRepository, Timer timer, bool stoppedBySystem, int? workTypeId = null)
        {
            if (timer == null || timer.DateTimeStart == null || timer.DateTimeEnd == null)
                return false;

            var start = timer.DateTimeStart.Value;
            var end = timer.DateTimeEnd.Value;

            double duration = 0;
            DateTime? overlapStart = null;
            DateTime? overlapEnd = null;
            TimeRange timeRange = null;

            // Get all time ranges
            var allRanges = await timeRangeRepository.GetAll();

            // If tenant has no time range settings configured, fall back to full timer duration
            if (allRanges == null || !allRanges.Any())
            {
                overlapStart = start;
                overlapEnd = end;
                duration = (end - start).TotalHours;
            }
            else
            {
            foreach (var tr in allRanges)
            {
                // Parse FromTime and ToTime as TimeSpan
                if (!TimeSpan.TryParse(tr.FromTime, out var fromTime) || !TimeSpan.TryParse(tr.ToTime, out var toTime))
                    continue; // skip invalid time ranges

                // Build DateTime for this day
                var rangeStart = start.Date.Add(fromTime);
                var rangeEnd = start.Date.Add(toTime);

                // If ToTime is less than FromTime, it means the range crosses midnight
                if (toTime < fromTime)
                    rangeEnd = rangeEnd.AddDays(1);

                // Calculate overlap
                overlapStart = start > rangeStart ? start : rangeStart;
                overlapEnd = end < rangeEnd ? end : rangeEnd;

                if (overlapStart.HasValue && overlapEnd.HasValue && overlapEnd > overlapStart)
                {
                    duration = (overlapEnd.Value - overlapStart.Value).TotalHours;
                    timeRange = tr;
                    break;
                }
            }
            }

            if (timer.ModuleId == (int)ModuleIdConstants.ORDER)
            {
                var hour = new Hour
                {
                    Order_Id = timer.RecordId,
                    User_Id = timer.UserId,
                    Work_Id = workTypeId ?? timeRange?.WorkTypeId,
                    Start_Date = overlapStart ?? start,
                    End_Date = overlapEnd ?? end,
                    Amount = (decimal?)duration,
                    To_Invoice = (decimal?)duration,
                    Created_At = DateTime.Now,
                    Updated_At = DateTime.Now,
                    CreatedBy = timer.UserId,
                    Updated_By = timer.UserId,
                    Break_Hr = 0,
                    State = Constants.HOUR_STATE_NOT_DELIVERED,
                    Type = Constants.HOUR_TYPE_WORKING,
                    StoppedBySystem = stoppedBySystem
                };

                var hourObj = await hourRepository.Add(hour);
            }

            return true;
        }
    }
}
