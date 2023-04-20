using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ReminderDAL
{
    public interface IReminderProcedureRepository
    {
        Task<int> SetNotificationsInQueue();
        Task<List<NotificationsQueueEmailModel>> GetNotificationsFromQueue();
        Task<int> UpdateNotificationsStatus_InBulk(string ids);
        Task<BankGuaranteeEmailData> GetBank_Guarantee_EmailData(int id);
        Task<NotificationTemplate> GetMessageBody(string TypeCode);
        Task<List<BankGuaranteeEmailData>> GetOrderParticipantEmails_ByOrderId(int id);
        Task<ToDoEmailData> GetToDoEmails_ById(int id);
        Task<Expertise_EmailDataBase> GetExpertiseEmails_ById(int id);
        Task<List<EmailDataBase>> GetEmail_Address_By_Role_Id(int Role_Id);
    }
}
