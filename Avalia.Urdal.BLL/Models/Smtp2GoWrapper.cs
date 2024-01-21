
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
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

    public class Smtp2GoMailSearchRequest
    {
        public string api_key { get; set; }
        public string filter_query { get; set; }
        public int limit { get; set; }
    }

    public class Smtp2GoMailSearchResponse
    {
        public string request_id { get; set; }
        public Smtp2GoMailData data { get; set; }
    }

    public class Smtp2GoMailData
    {
        public int count { get; set; }
        public List<Smtp2GoMailEmail> emails { get; set; }
        public string continue_token { get; set; }

        public string error { get; set; }
        public string error_code { get; set; }
    }

    public class Smtp2GoMailEmail
    {
        public string subject { get; set; }
        public DateTime delivered_at { get; set; }
        public string process_status { get; set; }
        public string email_id { get; set; }
        public string status { get; set; }
        public int total_clicks { get; set; }
    }
}
