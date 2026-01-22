using System;

namespace Avalia.Urdal.BLL.Models
{
    public class SmsWrapper
    {

    }

    public class SmsRequestModel
    {
        public string Phone { get; set; }
        public int? ModuleId { get; set; }
        public int? RecordId { get; set; }
    }

    public class SmsSentTrackModuleRef
    {
        public int ModuleId { get; set; }
        public int RecordId { get; set; }
    }


    public class SmsViewModel
    {
        public string Body { get; set; }
        public DateTime DateSent { get; set; }
        public string From { get; set; }
        public string Status { get; set; }
        public string To { get; set; }
        public long? Schedule { get; set; }
        public string MessageId { get; set; }
    }

    public class SmsSendModel
    {
        public int? ModuleId { get; set; }
        public int? RecordId { get; set; }
        public List<int> RecordIds { get; set; }
        public string From { get; set; }
        public string SmsContent { get; set; }
        public string ScheduleType { get; set; } // specific_time, after_hours
        public DateTime? SendAtSpecificTime { get; set; }
        public decimal? SendAfterHours { get; set; }

        // pass either to or phoneNumbers
        // public string To { get; set; }
        public List<string> PhoneNumbers { get; set; }
        public int? ModuleRecordId { get; set; }
        public bool SendFromOwnNumber { get; set; }
        public bool? SelectMobile { get; set; }
        public bool? SelectWorkphone { get; set; }
    }

}
