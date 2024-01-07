using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductPrintLabelModel
    {
        public List<int> ids { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double width { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double height { get; set; }
    }
}
