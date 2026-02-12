using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{
    public class ProductSearchModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public int UnitId { get; set; }
        public int? Group_Id { get; set; }
        public string UnitName { get; set; }
        public bool IsActive { get; set; }
        public bool IsPackage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SalesPrice { get; set; }
        public bool? OpenStructure { get; set; }
        public string Type { get; set; }
        public bool BatchRequired { get; set; }
        public bool? Equipment { get; set; }
        public int? EarningGroupId { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string SupplierArticleName { get; set; }
        public string SupplierName { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? EarningPercentageValue { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercentageValue { get; set; }

        public bool? SetNoDiscountAndEarning { get; set; }
        public int Operation_Type { get; set; }
        public int Workflow_Id { get; set; }
        public string Workflow_States { get; set; }
        public bool? StockItem { get; set; }
        public bool? ProductWorkFlow_Is_Generate_Win { get; set; }

        public string NameWithNumber { get; set; }
        public int PaddingIndex { get; set; }
        public int VATId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Qty { get; set; }
        public List<ProductSearchModel> Products { get; set; }
        public bool HasAlternatives { get; set; }
        public string AlternativeNumbers { get; set; }
    }
}
