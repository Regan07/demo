using System;

namespace Avalia.Urdal.API.Models
{
    public class SmsWrapper
    {

    }

    public class SmsRequestModel
    {
        public string Phone { get; set; }
    }

    public class SmsViewModel
    {
        public string Body { get; set; }
        public DateTime DateSent { get; set; }
        public string From { get; set; }
        public string Status { get; set; }
        public string To { get; set; }
    }

    public class SmsSendModel
    {
        public string From { get; set; }
        public string To { get; set; }
        public string SmsContent { get; set; }
    }

}
