using System;

namespace Avalia.Urdal.DTO
{
    /// <summary>
    /// DTO for WebhookConfiguration create/update operations
    /// </summary>
    public class WebhookConfigurationDTO
    {
        public string Name { get; set; }
        public string ApiUrl { get; set; }
        public string AuthHeaderKey { get; set; }
        public string AuthHeaderValue { get; set; }
        public string Module { get; set; }
        public string Events { get; set; }
        public bool? IsActive { get; set; }
        public int? RetryCount { get; set; }
        public int? TimeoutSeconds { get; set; }
    }

    /// <summary>
    /// DTO for WebhookLog display
    /// </summary>
    public class WebhookLogDTO
    {
        public int Id { get; set; }
        public int WebhookConfigurationId { get; set; }
        public string WebhookName { get; set; }
        public string Module { get; set; }
        public string Event { get; set; }
        public int EntityId { get; set; }
        public string RequestPayload { get; set; }
        public int? ResponseStatus { get; set; }
        public string ResponseBody { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime TriggeredAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsSuccess { get; set; }
        public int AttemptNumber { get; set; }
    }

    /// <summary>
    /// Standardized payload structure sent to webhooks
    /// </summary>
    public class WebhookEventPayload
    {
        public string EventId { get; set; }
        public string Module { get; set; }
        public string Event { get; set; }
        public DateTime Timestamp { get; set; }
        public string TenantId { get; set; }
        public int EntityId { get; set; }
        public object Data { get; set; }
    }
}
