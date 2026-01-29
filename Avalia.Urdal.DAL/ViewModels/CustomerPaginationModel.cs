using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{

    public class ImportedCustomerWithAddress
    {
        public Customer Customer { get; set; }
        public CustomerAddress CustomerAddress { get; set; }
    }

    public class CustomerPaginationModel : Customer
    {
        public string ResponsibleName { get; set; }
        public string PriorityName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalSaleThisYear { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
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
        public DateTime? LastSmsSent { get; set; }
        public DateTime? LastMailSent { get; set; }
        public DateTime? LastInvoiceDate { get; set; }
        public int? LatestBookingStatus { get; set; }
        public int? Default_Building_Id { get; set; }
        public string Default_Building_Address { get; set; }
        public string Default_Building_Zip { get; set; }
        public string Default_Building_City { get; set; }
    }
}
