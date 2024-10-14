using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{

    public class OrderOverviewEarningAndDiscountBulkUpdate
    {
        public List<int> ids { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal?>))]
        public decimal? Discount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal?>))]
        public decimal? Earning { get; set; }
    }
}
