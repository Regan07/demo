using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class SupplierProductPackage
    {
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public bool IsPackage { get; set; }
        public float MinStock { get; set; }
        public float? Available { get; set; }
        public float? CostPriceNOK { get; set; }
        public bool BatchRequired { get; set; }
        public string CurrencyName { get; set; }
        public float? Discounted { get; set; }
        public string SupplierArticleNumber { get; set; }
    }
}
