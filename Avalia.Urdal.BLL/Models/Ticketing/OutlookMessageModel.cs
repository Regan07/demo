using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class OutlookMessageModel
    {
        public string mailid { get; set; }
        public string uniqueid { get; set; }
        public string subject { get; set; }
        public string recivedDateTime { get; set; }
        public OutLookRecipients sender { get; set; }
        public OutLookRecipients from { get; set; }
        public List<OutLookRecipients> toRecipents { get; set; }
        public List<OutLookRecipients> ccRecipents { get; set; }
        public List<OutLookRecipients> bccRecipents { get; set; }
        public string bodyPreview { get; set; }
        public string body { get; set; }
        public string webLink { get; set; }
        public bool hasAttachments { get; set; }
        public string messageId { get; set; }
        public string firstreferencemailid { get; set; }
        public object attachments { get; set; }
        public string ConverstaionId { get; set; }
        public string mailboxName { get; set; }
    }


    public class CombainedRecipients
    {
        public List<Recipient> ToRecipents { get; set; }
        public List<Recipient> CcRecipents { get; set; }
        public List<Recipient> BccRecipents { get; set; }
    }
    public class AttachmentModelForTicket
    {
        public string Id { get; set; }

        public DateTime LastModifiedDateTime { get; set; }

        public string Name { get; set; }

        public string ContentType { get; set; }

        public int Size { get; set; }

        public bool IsInline { get; set; }
        public string Extension { get; set; }

    }

    public class DownloadAtachment
    {
        public string filename { get; set; }
        public string FileOriginalName { get; set; }
        public string ContentId { get; set; }
        public string Domain { get; set; }
        public string Foldername { get; set; }
        public FileAttachment attachmentFile { get; set; }
    }

    public class ReplaceBodyContent
    {
        public int MailBoxId { get; set; }

        public string MessageId { get; set; }

        public string BodyContent { get; set; }

    }


    public class AttachmentRequestModel
    {
        public int MailBoxId { get; set; }

        public string MessageId { get; set; }
    }

    public class AttachmentInformations
    {
        public string Body { get; set; }
        public List<AttachmentModelForTicket> Attachments { get; set; }

    }
}
