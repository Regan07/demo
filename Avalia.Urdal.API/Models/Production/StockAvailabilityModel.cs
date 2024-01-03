using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models.Production
{
    public class StockAvailabilityModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public string Unit { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal RequiredQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal AvailableQty { get; set; }
    }
}
