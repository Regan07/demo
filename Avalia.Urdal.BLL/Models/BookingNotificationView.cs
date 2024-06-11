using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class BookingNotificationView
    {
        public string CustomerEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public Booking Booking { get; set; }
        public List<SmsSendModel> SmsSendModels { get; set; }
    }
}
