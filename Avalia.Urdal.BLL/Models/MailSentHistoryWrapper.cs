using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class MailSentHistoryWrapper : MailSentHistory
    {
        public List<int> RecordIds { get; set; }
        public int MailTemplateId { get; set; }
        public bool SendSeparateMailEachRecipient { get; set; }
    }

}
