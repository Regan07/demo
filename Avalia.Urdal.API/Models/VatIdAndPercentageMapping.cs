using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class VatIdAndPercentageMapping
    {
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float Percentage { get; set; }
    }
}
