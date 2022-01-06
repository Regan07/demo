using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
{
    public interface ISendNotificationsService
    {
        void SetEmailNotification(NotificationsQueueEmailModel request);
    }
}
