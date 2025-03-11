using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Microsoft.Graph;
using Newtonsoft.Json;

namespace Avalia.Urdal.BLL.Models
{
    public class ServiceContractPaginationRequest : PaginationRequest
    {
        public int? CustomerId { get; set; }
        public int? FacilityId { get; set; }
        public int? Id { get; set; }
        public List<int> Ids { get; set; }
        public int? TypeId { get; set; }
        public List<int> TypeIds { get; set; }
        public int? StatusId { get; set; }
        public List<int> StatusIds { get; set; }
        public bool? FixedPriceAgreement { get; set; }
        public int? Interval { get; set; }
        public int? ResponsibleId { get; set; }
        public List<int> ResponsibleIds { get; set; }
        public List<int> MonthIds { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public DateTime? LastOrderStartDateFrom { get; set; }
        public DateTime? LastOrderStartDateTo { get; set; }
    }

    public class ServiceContractMaxCount
    {
        public int? Count { get; set; }
    }

    public class ServiceContractRelateEquipmentRequest
    {
        public int ServiceContractId { get; set; }
        public int EquipmentId { get; set; }
    }

    public class ServiceContractDeleteEquipmentRequest
    {
        public int ServiceContractId { get; set; }
        public int EquipmentId { get; set; }
    }

    public class ServiceContractRecalculateRequest
    {
        public int AdjustmentBy { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CurrentIndex { get; set; }
        public virtual int? Percentage { get; set; }
        public virtual double? RoundBy { get; set; }
    }
}
