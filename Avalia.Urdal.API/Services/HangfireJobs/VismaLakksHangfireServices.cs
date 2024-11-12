using System.Collections.Generic;
using System;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using System.Linq;
using Newtonsoft.Json;
using Hangfire;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class VismaLakksHangfireServices : IVismaLakksHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public VismaLakksHangfireServices(ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }


        private async Task<Tenant> getTenantByDomain(string domain)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.Domain.ToLower().Trim() == domain.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncContactsFromHangfire(string domain, int userId, List<int> contactIds)
        {
            var tenant = await getTenantByDomain(domain);
            if (tenant == null)
            {
                throw new Exception("Tenant is not found!");
            }
            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            try
            {
                IVismaLakksServices vismaLakksServices = new VismaLakksServices(_configuration, _logger, _connectionStringProvider, _backgroundActionsManager, tenant);
                IDBRepository<Contact> contactsRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);


                //add notification
                await notificationSaverServices.AddNotification("Contacts visma sync is initiated!", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                var contacts = await contactsRepository.GetMultiple(x => contactIds.Contains(x.Id));
                var syncStaus = await vismaLakksServices.SyncContacts(contacts.ToList());

                bool isFailed = syncStaus != null && syncStaus.StatusMessages != null && syncStaus.StatusMessages.Any();

                if (isFailed)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Contacts visma sync failed!", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, JsonConvert.SerializeObject(syncStaus));
                } 
                else
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Contacts visma sync is completed!", userId, (int)ModuleIdConstants.CONTACT, 0, Constants.NOTIFICATION_STATUS_SUCCESS, JsonConvert.SerializeObject(syncStaus));
                }

            }
            catch(Exception ex) 
            {
                //add notification
                await notificationSaverServices.AddNotification("Contacts visma sync failed!", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
        }
    }
}
