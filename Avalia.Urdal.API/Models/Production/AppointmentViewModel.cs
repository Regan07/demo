using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models.Production
{
    public class AppointmentViewModel : Appointment
    {
        public int? OrderNumber { get; set; }
        public string OrderName { get; set; }
    }

    public class HasAppointmentUpdate
    {
        public bool HasDiscrepancy { get; set; }
        public bool IsTimeModified { get; set; }
    }
}
