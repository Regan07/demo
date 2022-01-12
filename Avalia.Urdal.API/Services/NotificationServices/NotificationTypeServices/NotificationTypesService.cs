using Avalia.Urdal.API.Models.NotificationTemplate;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.DTO.Enum;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices
{
    public class NotificationTypesService: INotificationTypesService
    {
        private readonly IReminderProcedureRepository _notificationTemplate;
        public NotificationTypesService(IReminderProcedureRepository notificationTemplate)
        {
            _notificationTemplate = notificationTemplate;
        }

        public NotificationTemplate GetNotificationTemplateByCode(Enum_NotificationCode TypeCode)
        {
            NotificationTemplate messageBody =_notificationTemplate.GetMessageBody(TypeCode.ToString());
            if (messageBody == null)
            {
                NotificationTypes tmpBody = GetNotificationTypes(TypeCode.ToString());
                messageBody.SMSTemplate = tmpBody.SMS_ExampleTemplate;
                messageBody.EmailTemplate = tmpBody.Email_ExampleTemplate;
            }
            return messageBody;
        }

        public NotificationTypes GetNotificationTypes(string TypeCode)
        {
            return GetNotificationTypesList().Where(c => c.TypeCode == TypeCode).FirstOrDefault();
        }
        public List<NotificationTypes> GetNotificationTypes()
        {
            return GetNotificationTypesList();
        }
        private List<NotificationTypes> GetNotificationTypesList()
        {
            List<NotificationTypes> notificationTypes = new List<NotificationTypes>();
            List<NotificationTypeKeyWords> bankGuaranteeKeyWords = new List<NotificationTypeKeyWords>();
            // bankGuaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Name}"});
            bankGuaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{ProjectCode}" });

            notificationTypes.Add(new NotificationTypes
            {
                Email_ExampleTemplate = "Dear User,<br/> This is a bank guarantee notification for order #{ProjectCode}. <br/> Thanks!",
                SMS_ExampleTemplate = "Dear User, This is a bank guarantee notification for order #{ProjectCode}, Thanks",
                Title = "Bank Guarantee",
                TypeCode = "Bank_Guarantee",
                notificationTypeKeyWords = bankGuaranteeKeyWords

            });

            return notificationTypes;
        }
    }
}
