using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DTO
{
    public class CCSheetItemPaginationModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public bool ProductHasBatch { get; set; }
        public string ProductUnit { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Counted { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPrice { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }
        public int Total { get; set; }
        public bool IsSameAsDefaultLocation { get; set; }
        public bool IsStockExistsInOtherLocation { get; set; }
        public string ProductDefaultLocation { get; set; }

    }
}
