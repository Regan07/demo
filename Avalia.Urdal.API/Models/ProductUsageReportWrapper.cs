using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductUsageReportWrapper
    {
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
    }


    public class ProductUsagePerEmployeeReportResult
    {
        public string EmployeeName { get; set; }
        public int EmployeeId { get; set; }
        public List<ProductUsageReportPerProduct> Products { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalSalePrice { get; set; }
        public decimal TotalDb { get; set; }
    }

    public class ProductUsageReportPerProduct
    {
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public decimal UsedQty { get; set; }
        public decimal? Cost { get; set; }
        public decimal? Sale_Price { get; set; }
        public decimal? Db { get; set; }
        public int EmployeeId { get; set; }
    }


}
