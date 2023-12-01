using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{

    public class MSGraphWebhookNotificationResponse
    {
        public List<MSGraphWebhookNotification> value { get; set; }
    }

    public class MSGraphWebhookNotification
    {
        public string subscriptionId { get; set; }
        public string changeType { get; set; }
        public string clientState { get; set; }
        public MSGraphWebhookNotificationResourceData resourceData { get; set; }
    }

    public class MSGraphWebhookNotificationResourceData
    {
        public string id { get; set; }
    }

    public class TenantIdAndUserName
    {
        public int TenantId { get; set; }
        public string UserName { get; set; }
    }

    public class WebhookNotificationHangfireIdWithTimestamp
    {
        public string HangfireJobId { get; set; }
        public DateTime NotificationTimestamp { get; set; }
    }
}
