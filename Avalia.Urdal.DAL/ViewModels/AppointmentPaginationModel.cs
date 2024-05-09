using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class AppointmentPaginationModel : Appointment
    {
        public string Customer_Name { get; set; }
        public int? Customer_Id { get; set; }
        public string Lead_Name { get; set; }
        public string Order_Name { get; set; }
        public int? Order_Number { get; set; }
        public string TypeName { get; set; }
        public string TypeShortName { get; set; }
        public string StatusName { get; set; }
        public string StatusShortName { get; set; }
        public string AppointmentForName { get; set; }

        public int Total { get; set; }
    }
}
