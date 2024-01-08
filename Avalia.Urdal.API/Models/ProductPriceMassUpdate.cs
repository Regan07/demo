using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class ProductPriceMassUpdate
    {
        public int SupplierId { get; set; }
        public List<int> ProductGroups { get; set; }
        public DateTime Date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal AdjustByVal { get; set; }
    }
}
