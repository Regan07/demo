using Avalia.Urdal.Extensions;
using System;
using System.Text.Json.Serialization;

namespace Avalia.Urdal.DTO
{
    public class BuildingPaginationModel
    {
        public int Id { get; set; }

        public string Address { get; set; }

        public string Short_Name { get; set; }
        public string Zip { get; set; }

        public string City { get; set; }

        public string Comment { get; set; }

        public int? Visits_Qty_Year { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Hours_Per_Visit { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Phone { get; set; }
        public int? CustomerId { get; set; }
        public DateTime? Planned_Visit { get; set; }
        public DateTime? Last_visit { get; set; }
        public int Total { get; set; }
        public string SharePoint_Id { get; set; }
        public int? ServiceInterval { get; set; }
        public int? ServiceContractCount { get; set; }
        public string ServiceContractIds { get; set; }
        public string ServiceContractName { get; set; }
    }
}
