using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class InspectionReportResult
    {
        public int Id { get; set; }
        public string ControlNumber { get; set; }
        public string Status { get; set; }
        public int? InspectedBy { get; set; }
        public string InspectedByName { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? EquipmentId { get; set; }
        public string EquipmentMachine { get; set; }
        public string EquipmentSerialNumber { get; set; }
        public string EquipmentNumber { get; set; }
        public string EquipmentBarcode { get; set; }
        public int? EquipmentTypeId { get; set; }
        public string EquipmentTypeName { get; set; }
        public int? EquipmentCategoryId { get; set; }
        public string EquipmentCategoryName { get; set; }
        public DateTime? LastInspectionDate { get; set; }
    }
}
