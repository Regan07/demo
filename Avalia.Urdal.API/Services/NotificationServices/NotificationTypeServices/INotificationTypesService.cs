using Avalia.Urdal.API.Models.NotificationTemplate;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Enum;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices
{
    public interface INotificationTypesService
    {
        NotificationTemplate GetNotificationTemplateByCode(Enum_NotificationCode TypeCode);
        NotificationTypes GetNotificationTypes(string TypeCode);
        List<NotificationTypes> GetNotificationTypes();
    }
}
