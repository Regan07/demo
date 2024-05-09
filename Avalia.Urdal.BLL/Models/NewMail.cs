using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class MailResponse
    {
        public string request_id { get; set; }
        public MailResultWithError data { get; set; }
    }
    public class MailResult
    {
        public string email_id { get; set; }
        public List<string> failures { get; set; }
        public int failed { get; set; }
        public int succeeded { get; set; }
    }
    public class MailResultWithError : MailResult
    {
        // Error result
        public string error { get; set; }
        public string error_code { get; set; }
    }
    public class AttachmentItem
    {
        public string fileblob { get; set; }
        public string filename { get; set; }
        public string mimetype { get; set; }
    }
    public class NewMail
    {
        public string api_key { get; set; }
        public List<AttachmentItem> attachments { get; set; }
        public string html_body { get; set; }
        public string text_body { get; set; }
        public string sender { get; set; }
        public string subject { get; set; }
        public List<string> to { get; set; }
        public List<string> cc { get; set; }
        public List<string> bcc { get; set; }
    }
}
