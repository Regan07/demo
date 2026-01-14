using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class OrdersInEquipment
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public string CustomerName { get; set; }
        public string ResponsibleName { get; set; }
        public string TypeName { get; set; }
        public int CustomerId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Category_Id { get; set; }
        public int? Status { get; set; }
        public int? Type_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Description { get; set; }
        public DateTime? Updated_On { get; set; }
        public int? Updated_By { get; set; }
        public string SharePoint_Id { get; set; }
        public string SharePoint_Link { get; set; }
        public bool? IsActive { get; set; }
    }

    public class OrderEquipmentRental
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int OrderNumber { get; set; }
        public int EquipmentId { get; set; }
        public string Number { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? RentStart { get; set; }
        public DateTime? RentEnd { get; set; }
        public string Comments { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceMonthly { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceOneTime { get; set; }
        public bool? IsPaused { get; set; }
        public DateTime? PausedOn { get; set; }
        public string PauseResumeList { get; set; }
        public int PausedBy { get; set; }
        public DateTime? ResumedOn { get; set; }
        public int ResumedBy { get; set; }
        public string ModelName { get; set; }
        public string Barcode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }
        public bool? IsInvoiced { get; set; }
        public string RentalPeriod { get; set; }
        public bool SkipHolidays { get; set; }
        public int? SkipWeekends { get; set; }
        public string RentalInvoiceType { get; set; }
    }

    public class OrderEquipmentRentalPaginationRequest : PaginationRequestIntegration
    {
        public int OrderId { get; set; }
        public DateTime? RentStart_From {get; set; }
        public DateTime? RentStart_Till {get; set; }
        public DateTime? RentEnd_From {get; set; }
        public DateTime? RentEnd_Till {get; set; }
        public string RentalInvoiceType { get; set; }
    }
}
