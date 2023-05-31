using System;
using System.Collections.Generic;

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

    public class WebHookResponse
    {
        public string request_id { get; set; }
        public WebhookResponseWithError data { get; set; }
    }
    public class Webhook
    {
        // Success result
        public int id { get; set; }
        public string url { get; set; }
        public string api_key { get; set; }
        public List<string> events { get; set; }
        public List<string> usernames { get; set; }
    }
    public class WebhookResponseWithError : Webhook
    {
        // Error result
        public string error { get; set; }
        public string error_code { get; set; }
    }
}
