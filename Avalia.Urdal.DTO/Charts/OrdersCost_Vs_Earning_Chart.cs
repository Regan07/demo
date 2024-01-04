using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DTO.Charts
{
    public class OrdersCost_Vs_Earning_Chart
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Earning { get; set; }
        public decimal Sum_Ex_Vat { get; set; }
        public int InvoiceMonth { get; set; }
        public int RecordType { get; set; }
    }

}
