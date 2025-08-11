using MailKit.Net.Imap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class TicketImapClients
    {
        public string domain { get; set; }
        public int id { get; set; }
        public ImapClient ImapClient { get; set; }
        public bool In_Progress { get; set; }
    }

    public class EmailAddress
    {
        public string Name { get; set; }
        public string Address { get; set; }
    }

    public class Body
    {
        public string ContentType { get; set; }
        public string Content { get; set; }
    }

    public class Message
    {
        public string ODataEtag { get; set; }
        public string Id { get; set; }
        public DateTime ReceivedDateTime { get; set; }
        public string Subject { get; set; }
        public bool IsRead { get; set; }
        public Body Body { get; set; }
        public EmailAddress From { get; set; }
        public List<EmailAddress> ToRecipients { get; set; }
        public List<EmailAddress> CcRecipients { get; set; }
        public List<EmailAddress> BccRecipients { get; set; }
    }

    public class ODataResponse
    {
        public string ODataContext { get; set; }
        public List<Message> Value { get; set; }
    }
}
