namespace Avalia.Urdal.API.Services.CronJobs.Services
{
    public interface IManageNotificationsService
    {
        void SetNotificationsInQueue();
        void SendNotifications();
    }
}
