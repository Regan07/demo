using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_MailSentHistorySimplifiedModel : DTO_IdEntity
    {
        public virtual int ModuleId { get; set; }
        public virtual int RecordId { get; set; }
        public virtual string FromAddress { get; set; }
        public virtual string To { get; set; }
        public virtual string Cc { get; set; }
        public virtual string Bcc { get; set; }
        public virtual string Subject { get; set; }
        public virtual DateTime SentOn { get; set; }
        public virtual int SentBy { get; set; }
        public virtual int? TemplateId { get; set; }
        public virtual string MailId { get; set; }
        public virtual string MailStatus { get; set; }
        public virtual string Smtp2GoMessage { get; set; }
        public virtual DateTime? MailStatusUpdatedAt { get; set; }
    }
}
