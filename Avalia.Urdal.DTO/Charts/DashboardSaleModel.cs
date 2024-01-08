using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DTO.Charts
{
    public class DashboardSaleModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalValue { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public string RecordType { get; set; }
    }
    public class DashboardSaleData
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ThisMonthSale { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ThisYearSale { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalOfferValue { get; set; }
    }
}
