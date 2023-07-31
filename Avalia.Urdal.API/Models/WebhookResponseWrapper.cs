using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class WebhookMailResponse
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
    public class WebhookDeleteRequest
    {
        public string api_key { get; set; }
        public int id { get; set; }
    }
    public class WebhookResponseWithError : Webhook
    {
        // Error result
        public string error { get; set; }
        public string error_code { get; set; }
    }
}
