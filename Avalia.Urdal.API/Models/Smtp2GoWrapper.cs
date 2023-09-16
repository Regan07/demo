using System;

namespace Avalia.Urdal.API.Models
{
    public class Smtp2GoWrapper
    {
    }

    public class Smtp2GoWebhookResponse
    {
        public string sender { get; set; }
        public string[] recipients { get; set; }

        public string email_id { get; set; }
        public string Event { get; set; }

        public string subject { get; set; }
        public string context { get; set; }
        public string message { get; set; }
        public string auth { get; set; }
        public DateTime time { get; set; }
        public DateTime sendtime { get; set; }
    }
}
