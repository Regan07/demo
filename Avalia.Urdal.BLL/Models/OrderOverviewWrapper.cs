using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderOverviewWrapper
    {
    }

    public class OrderOverviewGetViewFilter : PaginationRequest
    {
        public int InvoicedFilter { get; set; }//1 = invoiced , 2 = not invoiced
        public int ProductHourFilter { get; set; }// 1- only products, 2 - only hours
        public int ExcludedFromInvoiceFilter { get; set; } // 1 - excluded only, 2 - not excluded only
        public DateTime? InvoiceDate_From { get; set; }
        public DateTime? InvoiceDate_Till { get; set; }
        public DateTime? HourFilledDate_From { get; set; }
        public DateTime? HourFilledDate_Till { get; set; }
        public List<int> ProductGroups { get; set; }
        public List<string> EnabledColumns { get; set; }
        public List<string> ZonesFilter { get; set; }

        public DateTime? CreatedDate_From { get; set; }
        public DateTime? CreatedDate_Till { get; set; }

        public StockFilter? StockFilter { get; set; }
    }

    public class OrderOverviewPackageContent
    {
        public decimal? Qty { get; set; }
        public string UnitName { get; set; }
        public string Description { get; set; }
    }

    public class OrderMaterialParentRow
    {
        public int ProductId { get; set; }
        public string Number { get; set; }
        public string ProductText { get; set; }
        public string UnitName { get; set; }
        public decimal? Qty { get; set; }
        public int? Order_Index { get; set; }
    }

    public class HosePackageModel
    {
        public string Name { get; set; }
        public string Comments { get; set; }
        public string CodeValue { get; set; }
        public string HoseLength { get; set; }
    }

    public class HoseModel 
    {
        public HosePackageModel HosePackageModel { get; set; }
        public List<HoseCodeProduct> Products { get; set; }
    }

    public class HoseCodeProduct
    {
        public int ProductId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPrice { get; set; }
    }

    public enum StockFilter
    {
        All,
        StockAvailable,
        Backlog,
        Picked
    }

    public class OrderOverviewForPriceUpdate
    {
        public int OrderId { get; set; }
        public List<OrderOverview> OrderOverviews { get; set; }
    }

    public class CreateGroupRequest
    {
        public int Order_Id { get; set; }
        public List<int> SelectedItemIds { get; set; }
    }
}
