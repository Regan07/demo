using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CCSheetPaginationModel : CCSheet
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Stock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Difference { get; set; }
        public string WarehouseName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Counted { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Counted { get; set; }

        public string Type { get; set; }
        public int Total { get; set; }
    }
}
