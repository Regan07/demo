using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Models
{
    public class ReceiptViewModel
    {
        public string Description { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double Price { get; set; }
        public bool IsTotal { get; set; }
    }
}
