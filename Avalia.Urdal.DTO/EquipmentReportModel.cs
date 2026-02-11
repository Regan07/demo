using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class EquipmentWithLastInspectionReportResult
    {
        public int Id { get; set; }
        public string Machine { get; set; }
        public string Serial_Number { get; set; }
        public string Number { get; set; }
        public string Barcode { get; set; }
        public int? EquipmentAreaId { get; set; }
        public string EquipmentAreaName { get; set; }
        public string FabricateName { get; set; }
        public string ModelName { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime? NextInspectionDate { get; set; }
        public DateTime? LastInspectionDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int? InspectedBy { get; set; }
        public string Status { get; set; }
    }
}
