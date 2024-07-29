using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class NotificationSaverServices
    {
        private readonly IDBRepository<Notification> _notificationRepository;

        public NotificationSaverServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
        IDBBackgroundActionsManager backgroundActionsManager,
        Tenant tenant)
        {
            _notificationRepository = new DBRepository<Notification>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
        }

        public async Task AddNotification(string title, int userId, int moduleId, int recordId, int status, string detail)
        {
            Notification notification = new Notification();
            notification.Title = title;
            notification.DateAt = DateTime.Now;
            notification.IsRead = false;
            notification.ForUserId = userId;
            notification.ModuleId = moduleId;
            notification.RecordId = recordId;
            notification.Status = status;

            if(!string.IsNullOrEmpty(detail))
            {
                if (detail.Length > 3000)
                {
                    notification.Detail = detail.Substring(0, 3000);
                }
                else
                {
                    notification.Detail = detail;
                }
            }

            await _notificationRepository.Add(notification);

        }

    }
}
