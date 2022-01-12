using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.NotificationTemplate
{
    public class NotificationTypes
    {
        public string TypeCode { get; set; }
        public string Title { get; set; }
        public string Email_ExampleTemplate { get; set; }
        public string SMS_ExampleTemplate { get; set; }
        public List<NotificationTypeKeyWords> notificationTypeKeyWords { get; set; }
    }
    public class NotificationTypeKeyWords
    {
        public string Keyword { get; set; }
        public bool IsMandatory { get; set; }
    }
}
