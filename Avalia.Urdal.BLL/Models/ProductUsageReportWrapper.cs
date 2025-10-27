using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductUsageReportWrapper
    {
    }

    public class ProductUsageLocationWithNoStockFilter
    {
        public List<int> WarehouseIds { get; set; }
    }

    public class ProductUsagePerEmployeeReportFilter
    {
        public List<int> Employees { get; set; }
        public List<string> ProductTypes { get; set; }
        public List<int> Products { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public List<string> SelectedColumns { get; set; }
        public string Locale { get; set; }
        public int? InvoicedFilter { get; set; }
    }


    public class ProductUsagePerEmployeeReportResult
    {
        public string EmployeeName { get; set; }
        public int EmployeeId { get; set; }
        public List<ProductUsageReportPerProduct> Products { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalQty { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalCost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalSalePrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalDb { get; set; }
    }

    public class ProductUsageReportPerProduct
    {
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UsedQty { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Db { get; set; }
        public int EmployeeId { get; set; }
    }


}
