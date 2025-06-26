using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class MailModel
    {
        public string MailId { get; set; }
        public string UniqueId { get; set; }
        public string Subject { get; set; }
        public string MailFrom { get; set; }
        public string MailTo { get; set; }
        public string MailCc { get; set; }
        public string MailBcc { get; set; }
        public string Body { get; set; }
        public DateTime DateTime { get; set; }
        public string MailReferences { get; set; }
        public string FirstReferenceMailId { get; set; }
        public List<MailAttachmentModel> Attachments { get; set; }
        public List<MergedMailDTO> MergedMails { get; set; }
    }

    public class MergedMailDTO
    {
        public string MailId { get; set; }
        public string UniqueId { get; set; }
        public string Subject { get; set; }
        public string MailFrom { get; set; }
        public string MailTo { get; set; }
        public string Body { get; set; }
        public DateTime DateTime { get; set; }
        public string MailReferences { get; set; }
        public string FirstReferenceMailId { get; set; }
        public List<MailAttachmentModel> Attachments { get; set; }
    }

    public class MailAttachmentModel
    {
        public int Id { get; set; }
        public int MailId { get; set; }
        public string FilePath { get; set; }
        public string OriginalFileName { get; set; }
        public string Extension { get; set; }
        public string SharePointId { get; set; }
        public string SharePointUrl { get; set; }
    }

    public class MailAddress
    {
        public string Address { get; set; }
        public string Name { get; set; }
    }

    public class SingleId
    {
        public string id { get; set; }
    }

    public class SingleIntegerId
    {
        public int id { get; set; }
    }

    public class MergeMailModel
    {
        public int ParentTicketId { get; set; }
        public List<int> ChildTicketIds { get; set; }
    }

    public class TicketWithOrder
    {
        public int Id { get; set; }
        public int Number { get; set; }
    }
}
