using Avalia.Urdal.BLL.Models.NotificationTemplate;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Enum;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices
{
    public interface INotificationTypesService
    {
        Task<NotificationTemplate>  GetNotificationTemplateByCode(Enum_NotificationCode TypeCode);
        NotificationTypes GetNotificationTypes(string TypeCode);
        List<NotificationTypes> GetNotificationTypes();
    }
}
