using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class CCSheetCountHistoryModel
    {
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Counted { get; set; }

        public virtual DateTime? CountedOn { get; set; }
        public string CountedByName { get; set; }
        public string WarehouseName { get; set; }
        public string LocationName { get; set; }
    }
}
