using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class MailRequestModel
    {
        public string subject { get; set; }
        public string content { get; set; }
        public List<OutLookRecipients> ToRecipients { get; set; }
        public List<OutLookRecipients> ccRecipients { get; set; }
        public List<OutLookRecipients> bccRecipients { get; set; }

        public string MessageId { get; set; }

        public string MailboxId { get; set; }

        public string Comment { get; set; }

        //  public List<MailAttachment> attachments { get; set; }   

        public List<string> attachmentsFilePath { get; set; }
        public OutLookRecipients From { get; set; }
    }


    public class OutlookTicketPayload
    {
        public string conversationId { get; set; }
        public int? mailBoxId { get; set; }
        public int? TicketId { get; set; }
    }


    public class MicrosoftMailModel
    {
        public string subject { get; set; }
        public MailBody body { get; set; }
        public List<OutLookRecipients> ToRecipients { get; set; }
        public List<OutLookRecipients> ccRecipients { get; set; }
        public List<OutLookRecipients> bccRecipients { get; set; }
        public List<MicrosoftMailAttachment> attachments { get; set; }
    }


    public class MailBody
    {
        public string contentType = "Text";
        public string content { get; set; }
    }
    public class OutLookRecipients
    {
        public EmailAddresss emailAddress { get; set; }
    }

    public class EmailAddresss
    {
        public string address { get; set; }
        public string name { get; set; }
    }

    public class MicrosoftMailAttachment
    {

        [JsonProperty("@odata.type")]
        public string odatatype = "#microsoft.graph.fileAttachment";
        public string name { get; set; }



    }


    public class MailSendObject
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public List<string> ToAddresses { get; set; }
        public string From { get; set; }
    }
}
