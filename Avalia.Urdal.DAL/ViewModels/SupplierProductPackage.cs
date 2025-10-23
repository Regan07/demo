using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class SupplierProductPackage
    {
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public bool IsPackage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal MinStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Available { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPriceNOK { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? DiscountedNOK { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? ProductCostPriceNOK { get; set; }

        public bool BatchRequired { get; set; }
        public string CurrencyName { get; set; }
        public int? SupplierCurrencyId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Discounted { get; set; }
        public string SupplierArticleNumber { get; set; }
        public bool ProductWorkflow_Is_Generate_Win { get; set; }

        //
        public int? UnitId { get; set; }
        public int? UnitMatrixId { get; set; }
        public decimal? UnitQty { get; set; }
        public decimal? OrderQty { get; set; }
        public decimal? MinQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SupplierOrderCurrencyExchangeRate { get; set; }
        public string Supplier_AlternativeProductNumber_1 { get; set; }
        public string Supplier_AlternativeProductNumber_2 { get; set; }
        // public List<UnitMatrix> UnitMatrixes { get; set; }
    }
}
