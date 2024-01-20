using Avalia.Urdal.BLL.Models.NotificationTemplate;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.NotificationServices
{
    public interface INotificationTemplateService
    {
        NotificationTypes GetNotificationTypes(string TypeCode);
        // List<NotificationTypes> GetNotificationTypes();
    }
}
