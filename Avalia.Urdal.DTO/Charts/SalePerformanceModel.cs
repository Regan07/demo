using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DTO.Charts
{
    public class SalePerformanceModel
    {
        public int Product_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sale { get; set; }
        public string Name { get; set; }
        public int InvoiceMonth { get; set; }
    }
}
