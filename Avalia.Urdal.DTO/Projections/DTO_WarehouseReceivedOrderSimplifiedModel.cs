using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseReceivedOrderSimplifiedModel : DTO_IdEntity
    {
        public virtual string BatchNumber { get; set; }
        public virtual int WarehouseId { get; set; }
        public virtual int ProductId { get; set; }
        public virtual int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal ReceivedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? AdjustedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? UnitQty { get; set; }
        public virtual int OrderItemId { get; set; }
        public virtual DateTime ReceivedOn { get; set; }
    }

    public class DTO_WarehouseReceivedOrderSimplifiedModelWithPrice : DTO_WarehouseReceivedOrderSimplifiedModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? DiscountedNOK { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? CostPriceNOK { get; set; }
    }
}
