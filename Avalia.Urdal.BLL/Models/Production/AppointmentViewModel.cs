using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class AppointmentViewModel : Appointment
    {
        public int? OrderNumber { get; set; }
        public string OrderName { get; set; }
        public string OrderCustomerName { get; set; }
        public int OccuranceId { get; set; }
        public bool? SyncToOutlook { get; set; }
    }

    public class HasAppointmentUpdate
    {
        public bool HasDiscrepancy { get; set; }
        public bool IsTimeModified { get; set; }
    }

    public class AppointmentNotificationView
    {
        public List<string> Attendees { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public Appointment Appointment { get; set; }
        public List<SmsSendModel> SmsSendModels { get; set; }
    }
}
