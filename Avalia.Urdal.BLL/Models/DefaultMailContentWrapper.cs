using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class MailContentGetModel
    {
        public int RecordId { get; set; }
        public int Module { get; set; }
        public string Action { get; set; }
        public int UserId { get; set; }
        public string Lang { get; set; } // Language code: en, no, po, sw
    }

    public class DefaultMailContentViewModel : DefaultMailContent
    {
        public string PlaceHoldersReplacedContent { get; set; }
        public string PlaceHoldersReplacedSubject { get; set; }
    }

    public class BookingMailContentViewModel : MailContentGetModel
    {
        public int CustomerBookingId { get; set; }
        public int CustomerId { get; set; }
        public int RecordModuleId { get; set; }
        public int ModuleId { get; set; }
    }

}
