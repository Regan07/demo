using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductPackageSimplifiedModel : DTO_IdEntity
    {
        public virtual int PackageId { get; set; }
        public virtual int ProductId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? UnitCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? SalesPrice { get; set; }
    }
}
