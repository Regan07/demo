using Avalia.Urdal.API.Models.NotificationTemplate;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services.NotificationServices
{
    public class NotificationTemplateService : INotificationTemplateService
    {
        //private readonly NotificationTypesService _notificationTypesService;
        //public NotificationTemplateService(NotificationTypesService notificationTypesService)
        //{
        //    _notificationTypesService = notificationTypesService;
        //}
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
            List<NotificationTypeKeyWords> guaranteeKeyWords = new List<NotificationTypeKeyWords>();
            // bankGuaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Name}"});
           guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{ProjectCode}" });

            //Bank_Guarantee
            notificationTypes.Add(new NotificationTypes
            {
                Email_ExampleTemplate = "Dear User,<br/> This is a bank guarantee notification for order #{ProjectCode}. <br/> Thanks!",
                SMS_ExampleTemplate = "Dear User, This is a bank guarantee notification for order #{ProjectCode}, Thanks",
                Title = "Bank Guarantee",
                TypeCode = "Bank_Guarantee",
                notificationTypeKeyWords = guaranteeKeyWords

            });

            //Due_Task_Reminder
            guaranteeKeyWords = new List<NotificationTypeKeyWords>();
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Name}" });
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Task}" });
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{DueDate}" });
            notificationTypes.Add(new NotificationTypes
            {
                Email_ExampleTemplate = "Dear {Name},<br/> This is a task reminder notification for task #{Task}. Task due date is {DueDate}. <br/> Thanks!",
                SMS_ExampleTemplate = "Dear {Name}, This is a task reminder notification for task #{Task}. Task due date is {DueDate}. Thanks!",
                Title = "Task Reminder",
                TypeCode = "Due_Task_Reminder",
                notificationTypeKeyWords = guaranteeKeyWords

            });

            //Due_Task_Reminder
            guaranteeKeyWords = new List<NotificationTypeKeyWords>();
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Title}" });
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{ExpireDate}" });
            notificationTypes.Add(new NotificationTypes
            {
                Email_ExampleTemplate = "Dear User,<br/> This is an expertise expires reminder notification for expertise #{Title}. It will be expired on {ExpireDate} <br/> Thanks!",
                SMS_ExampleTemplate = "Dear User,<br/> This is an expertise expires reminder notification for expertise #{Title}. It will be expired on {ExpireDate} Thanks!",
                Title = "Expertise Expires Reminder",
                TypeCode = "Expertise_Expires_Reminder",
                notificationTypeKeyWords = guaranteeKeyWords

            });

            return notificationTypes;
        }
    }
}
