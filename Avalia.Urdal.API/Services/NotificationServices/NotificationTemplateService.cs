using Avalia.Urdal.API.Models.NotificationTemplate;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.NotificationServices
{
    public class NotificationTemplateService : INotificationTemplateService
    {
        private readonly NotificationTypesService _notificationTypesService;
        public NotificationTemplateService(NotificationTypesService notificationTypesService)
        {
            _notificationTypesService = notificationTypesService;
        }
        public NotificationTypes GetNotificationTypes(string TypeCode)
        {
            return _notificationTypesService.GetNotificationTypes(TypeCode);
        }
        public List<NotificationTypes> GetNotificationTypes()
        {
            return _notificationTypesService.GetNotificationTypes();
        }
    }
}
