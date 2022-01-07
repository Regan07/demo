using Avalia.Urdal.DTO;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ReminderDAL
{
    public interface IReminderProcedureRepository
    {
        int SetNotificationsInQueue();
        List<NotificationsQueueEmailModel> GetNotificationsFromQueue();
    }
}
