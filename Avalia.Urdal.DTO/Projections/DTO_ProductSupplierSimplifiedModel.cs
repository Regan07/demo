using Avalia.Urdal.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductSupplierSimplifiedModel : DTO_IdEntity
    {
        public virtual int? ProductId { get; set; }
        public virtual string ArticleNumber { get; set; }
        public virtual int SupplierId { get; set; }
        public virtual bool IsMain { get; set; }
    }

    public class DTO_ProductSupplierSimplifiedModelForLowStock : DTO_IdEntity
    {
        public virtual int? ProductId { get; set; }
        public virtual string ArticleNumber { get; set; }
        public virtual int SupplierId { get; set; }
        public virtual bool IsMain { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Discounted { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? RealCostNOK { get; set; }
        public virtual int? CurrencyId { get; set; }
        public virtual string SupplierName { get; set; }
        public virtual string SupplierNumber { get; set; }
        public virtual string CurrencyName { get; set; }
        public virtual string DefaultLocation { get; set; }
    }
}
