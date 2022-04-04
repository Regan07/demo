using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ReminderDAL
{
    public interface IReminderProcedureRepository
    {
        int SetNotificationsInQueue();
        List<NotificationsQueueEmailModel> GetNotificationsFromQueue();
        int UpdateNotificationsStatus_InBulk(string ids);
        BankGuaranteeEmailData GetBank_Guarantee_EmailData(int id);
        NotificationTemplate GetMessageBody(string TypeCode);
        List<BankGuaranteeEmailData> GetOrderParticipantEmails_ByOrderId(int id);
        ToDoEmailData GetToDoEmails_ById(int id);
        Expertise_EmailDataBase GetExpertiseEmails_ById(int id);
        List<EmailDataBase> GetEmail_Address_By_Role_Id(int Role_Id);
    }
}
