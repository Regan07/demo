using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductPrintLabelModel
    {
        public List<int> ids { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double width { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double height { get; set; }
        public PrinterSize size { get; set; }
        public bool with_price { get; set; }
    }

    public enum PrinterSize
    {
        Small = 1,
        Medium = 2,
        Large = 3
    }
}
