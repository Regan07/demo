using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ProductUsageReportWrapper
    {
    }

    public class ProductUsagePerEmployeeReportFilter
    {
        public List<int> Employees { get; set; }
        public List<int> ProductTypes { get; set; }
        public List<int> Products { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public List<string> SelectedColumns { get; set; }
    }


    public class ProductUsagePerEmployeeReportResult
    {
        public string EmployeeName { get; set; }
        public int EmployeeId { get; set; }
        public List<ProductUsageReportPerProduct> Products { get; set; }
        public float TotalQty { get; set; }
        public float TotalCost { get; set; }
        public float TotalSalePrice { get; set; }
        public float TotalDb { get; set; }
    }

    public class ProductUsageReportPerProduct
    {
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public float UsedQty { get; set; }
        public float? Cost { get; set; }
        public float? Sale_Price { get; set; }
        public float? Db { get; set; }
        public int EmployeeId { get; set; }
    }


}
