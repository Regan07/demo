using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class MailSentHistoryWrapper : MailSentHistory
    {
        public List<int> RecordIds { get; set; }
        public int MailTemplateId { get; set; }
        public bool SendSeparateMailEachRecipient { get; set; }
        public string ScheduleType { get; set; } // specific_time, after_hours
        public DateTime? SendAtSpecificTime { get; set; }
        public decimal? SendAfterHours { get; set; }
        public string Document { get; set; }
    }

    public class ModuleReceordAndRecepients
    {
        public int RecordId { get; set; }
        // public List<string> Emails { get; set;}
        public List<GlobalPhoneNumberModel> PhoneNumbers { get; set; }
        public List<GlobalNameAndEmailModel> EmailsV2 { get; set; }
    }

}
