using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class MailBase
    {
        public string From { get; set; }
        public string Body { get; set; }
        public List<string> To { get; set; }
        public List<string> Cc { get; set; }
        public List<string> Bcc { get; set; }
        public List<int> Ticket_Id { get; set; }
        public List<int> Attachments { get; set; }
        public List<OutLookRecipients> ToRecipients { get; set; }
        public List<OutLookRecipients> ccRecipients { get; set; }
        public List<OutLookRecipients> BccRecipients { get; set; }
    }

    public class ComposeMail : MailBase
    {
        public string Subject { get; set; }
    }

    public class ReplyMail : MailBase
    {
        public string MailId { get; set; }
        public string MessageId { get; set; }

        public int MailboxId { get; set; }

        public string Comment { get; set; }
        public string Model { get; set; }
    }

    public class ForwardMail : MailBase
    {
        public string MailId { get; set; }
    }

}
