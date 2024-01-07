using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseOrderItemSimplifiedModel : DTO_IdEntity
    {
        public virtual int OrderId { get; set; }
        public virtual int ProductId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? ReceivedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? UnitQty { get; set; }
    }

    public class DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference : DTO_IdEntity
    {
        public virtual int? SaleOrderId { get; set; }
        public virtual int? SaleOrderlineId { get; set; }
    }

}
