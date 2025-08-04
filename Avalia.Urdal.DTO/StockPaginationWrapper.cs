using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DTO
{
    public class StockPaginationWrapper
    {
    }

    public class StockPaginationResult
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        public string SaleUnitName { get; set; }
        //public float OnStock { get; set; }
        //public float OnOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalePrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? BasePrice { get; set; }
        //public float? OnCustomerOrder { get; set; }
        //public float? Available { get; set; }
        //public List<int> ListOfWarehouseOrders { get; set; }
        //public List<int> ListOfCustomerOrders { get; set; }
        //public int WarehouseId { get; set; }
        //public int LocationId { get; set; }
        public int Total { get; set; }
        public int Id { get; set; } // check this, it is not on SP
        public string WarehouseIds { get; set; }
        public string LocationIds { get; set; }
        public int WarehouseId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Reserved { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }

    }

    public class StockPaginationWarehouse
    {
        public int WarehouseId { get; set; }
    }

    public class StockPaginationWarehouseLocation
    {
        public int LocationId { get; set; }
    }
    public class ProductStockSummary
    {
        public int ProductId { get; set; }
        public long TotalStock { get; set; }
    }


}
