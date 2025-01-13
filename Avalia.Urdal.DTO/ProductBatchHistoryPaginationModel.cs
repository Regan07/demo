using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class ProductBatchHistoryPaginationModel
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string Type { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
        public string BatchNumber { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public string LocationName { get; set; }
        public string WarehouseName { get; set; }
        public string ToWarehouseName { get; set; }
        public int FromLocationId { get; set; }
        public string FromLocationName { get; set; }
        public string WarehouseOrder_Type { get; set; }
        public string CustomerName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductCostPrice { get; set; }

        public int Total { get; set; }
    }
}
