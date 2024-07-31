using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using System.Globalization;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using System.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class CordelHangfireServices : ICordelHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAdminDBRepository<Tenant> _adminRepository;

        public CordelHangfireServices(ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAdminDBRepository<Tenant> adminRepository)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _adminRepository = adminRepository;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task SyncAllOrdersTillDate(string domain, DateTime syncTillDate, int userId)
        {
            var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant != null)
            {
                NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                //add notification
                await notificationSaverServices.AddNotification($"Cordel syncing untill {syncTillDate.ToString("dd.MM.yyyy")} has started.", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);
                bool syncFailed = false;
                try
                {
                    IDBRepository<CordelConfiguration> _cordelConfigurationRepository = new DBRepository<CordelConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    var cordelObj = await _cordelConfigurationRepository.GetSingle(x => x.Id != 0);
                    if (cordelObj != null) 
                    {
                        IDBRepository<OrderOverview> _orderOverViewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Order> _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        ICordelServices cordelServices = new CordelServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);

                        var allOrderOverviews = await _orderOverViewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModel>(x => x.Created_On != null && x.Created_On.Value.Date <= syncTillDate.Date && string.IsNullOrEmpty(x.Cordel_Id));
                        if (allOrderOverviews != null && allOrderOverviews.Any())
                        {
                            var orderIds = allOrderOverviews.Select(x => x.Order_Id).Distinct().ToList();
                            var orders = await _orderRepository.GetMultiple(x => orderIds.Contains(x.Id));
                            if (orders != null && orders.Any())
                            {
                                foreach (var order in orders)
                                {
                                
                                    var orderOverviews = allOrderOverviews.Where(x => x.Order_Id == order.Id);
                                    if (orderOverviews != null && orderOverviews.Any())
                                    {
                                        await cordelServices.SyncOrder(order, syncTillDate);
                                    }
                                }
                            }
                        }

                        cordelObj.ManualOrderSyncedTillDate = syncTillDate;
                        await _cordelConfigurationRepository.Update(cordelObj);
                
                    }

                } catch (Exception ex) 
                {
                    //add notification
                    syncFailed = true;
                    await notificationSaverServices.AddNotification($"Syncing orders to Cordel has failed until the date {syncTillDate.ToString("dd.MM.yyyy")}", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, $"Message: {ex.Message}, Error: {ex.ToString()}");
                }

                if (!syncFailed)
                {
                    //add notification
                    await notificationSaverServices.AddNotification($"Orders syncing to Cordel has been completed until the date {syncTillDate.ToString("dd.MM.yyyy")}", userId, 0, 0, Constants.NOTIFICATION_STATUS_SUCCESS, null);
                }
            }
        }
    }
}
