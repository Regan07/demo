using System;

namespace Avalia.Urdal.API.Models
{
    public class WebhookMailResponse
    {
        public string Sender { get; set; }
        public string[] Recipients { get; set; }

        public string Email_Id { get; set; }
        public string Event { get; set; }

        public string Subject { get; set; }
        public string Context { get; set; }
        public string Message { get; set; }
        public string Auth { get; set; }
        public DateTime time { get; set; }
        public DateTime sendtime { get; set; }
    }
}
