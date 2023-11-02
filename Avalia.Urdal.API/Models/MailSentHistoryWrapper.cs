using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class MailSentHistoryWrapper : MailSentHistory
    {
        public List<int> RecordIds { get; set; }
        public int MailTemplateId { get; set; }
    }

}
