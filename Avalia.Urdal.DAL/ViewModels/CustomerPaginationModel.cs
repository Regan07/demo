using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CustomerPaginationModel : Customer
    {
        public string ResponsibleName { get; set; }
        public decimal? TotalSaleThisYear { get; set; }
        public decimal? TotalSaleLastYear { get; set; }
        public DateTime? NextVisitDate { get; set; }
        public int Total { get; set; }
        public int? NextAppointmentId { get; set; }
        public int? NextAppointmentStatus { get; set; }
        public string NextAppointmentName { get; set; }
        public DateTime? NextAppointmentStartDate { get; set; }
        public string NextAppointmentStartAt { get; set; }
        public string NextAppointmentEndAt { get; set; }
        public bool IsAppointmentToday { get; set; }
        public string AppointmentColor { get; set; }
        public DateTime? LastNoteAddedAt { get; set; }
        public string SecondaryResponsibleName { get; set; }
    }
}
