using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ClickSendWrapper
    {
    }

    public class ClickSendMessageListResponse
    {
        public int http_code { get; set; }
        public string response_code { get; set; }
        public ClickSendMessageListData data { get; set; }
    }

    public class ClickSendMessageSentResponse
    {
        public int http_code { get; set; }
        public string response_code { get; set; }
        public string response_msg { get; set; }
        public ClickSendCreatedResponse data { get; set; }
    }

    public class ClickSendCreatedResponse
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal total_price { get; set; }
        public List<ClickSendSms> messages { get; set; }
    }

    public class ClickSendMessageListData
    {
        public int total { get; set; }
        public int per_page { get; set; }
        public int current_page { get; set; }
        public int last_page { get; set; }
        public string next_page_url { get; set; }
        public string prev_page_url { get; set; }
        public int from { get; set; }
        public int to { get; set; }
        public List<ClickSendSms> data { get; set; }
    }

    public class ClickSendSms
    {
        public string direction { get; set; }
        public string date { get; set; }
        public string to { get; set; }
        public string body { get; set; }
        public string status { get; set; }
        public string message_id { get; set; }
        public int? schedule { get; set; }
        public string message_price { get; set; }
        public string custom_string { get; set; }
        public string from { get; set; }
        public string status_code { get; set; }
        public string status_text { get; set; }
        public string error_code { get; set; }
        public string error_text { get; set; }
    }

    public class ClickSendComposeSmsArray
    {
        public List<ClickSendComposeSms> messages { get; set; }
    }

    public class ClickSendComposeSms
    {
        public string from { get; set; }
        public string source { get; set; }
        public string body { get; set; }
        public string to { get; set; }
        public long? schedule { get; set; }
        public string custom_string { get; set; }
    }


    public class ClickSendTokenAndSender
    {
        public string authToken { get; set; }
        public string sender { get; set; }
    }

    public class ClickSendOTPRequest
    {
        public int EmployeeId { get; set; }
        public string DisplayName { get; set; }
        public string CountryCode { get; set; }
    }

    public class ClickSendOwnNumberVerify
    {
        public string PhoneNumber { get; set; }
        public string Verification_Id { get; set; }
        public string Code { get; set; }
    }

    public class ApiClickSendResponse
    {
        [JsonProperty("id")]
        public string VerificationId { get; set; }

        [JsonProperty("own_number_id")]
        public string OwnNumberId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("verified_timestamp")]
        public DateTime? VerifiedAt { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
        public DateTime? RegistrationDate { get; set; }
    }

    public static class VerificationStatusCodes
    {
        public const string NotFound = "NOT_FOUND";
        public const string Expired = "EXPIRED";
        public const string Approaching = "APPROACHING_EXPIRY";
        public const string Valid = "VALID";
    }

    public class VerificationExpiryStatusResult
    {
        public string Code { get; set; }
        public int? DaysToExpiry { get; set; }
    }
}
