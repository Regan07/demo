using Avalia.Urdal.BLL.Models.NotificationTemplate;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.DTO.Enum;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices
{
    public class NotificationTypesService : INotificationTypesService
    {
        private readonly IReminderProcedureRepository _notificationTemplate;
        private readonly IConfiguration _configuration;
        public NotificationTypesService(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, Tenant tenant)
        {
            _configuration = configuration;
            _notificationTemplate = new ReminderProcedureRepository(_configuration, connectionStringProvider, tenant);
        }

        public async Task<NotificationTemplate> GetNotificationTemplateByCode(Enum_NotificationCode TypeCode)
        {
            NotificationTemplate messageBody = await _notificationTemplate.GetMessageBody(TypeCode.ToString());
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

            //Task_Reminder
            guaranteeKeyWords = new List<NotificationTypeKeyWords>();
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Name}" });
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{Task}" });
            guaranteeKeyWords.Add(new NotificationTypeKeyWords { IsMandatory = true, Keyword = "{DueDate}" });
            notificationTypes.Add(new NotificationTypes
            {
                Email_ExampleTemplate = "Hi {Name},<br/> This is a gentle reminder. The task #{Task} having due date on {DueDate}. <br/> Thanks!",
                SMS_ExampleTemplate = "Hi {Name}, This is a task reminder notification for task #{Task}. Task due date is {DueDate}. Thanks!",
                Title = "Task Reminder",
                TypeCode = "Due_Task_Reminder",
                notificationTypeKeyWords = guaranteeKeyWords

            });

            return notificationTypes;
        }
    }
}
