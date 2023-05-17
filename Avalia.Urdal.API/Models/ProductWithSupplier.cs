using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductWithSupplier
    {
        public Product product { get; set; }
        public ProductSupplier supplier { get; set; }
    }

    public class ProductWithWorkflowWIN : Product
    {
        public bool ProductWorkflow_Is_Generate_Win { get; set; }
    }

    public class PackageProduct
    {
        public string SupplierCurrency { get; set; }
        public ProductWithWorkflowWIN Product { get; set; }
        public float SupplierDiscount { get; set; }
        public int SupplierId { get; set; }
        public bool IsMainSupplier { get; set; }
        public float CostPriceNok { get; set; }
        public float OnCustomerOrder { get; set; }
        public string SupplierArticleNumber { get; set; }
    }

    public class PackageProductWithSupplierName : PackageProduct
    {
        public string SupplierName { get; set; }
    }

    public class ProductWithDefaultLocation : ProductWarehouseLocation
    {
        public string WarehouseName { get; set; }
        public string LocationName { get; set; }
        public List<WarehouseLocation> Locations { get; set; }
    }

    public class NestedPackageView : ProductPackage
    {
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public string SupplierName { get; set; }
        public int PaddingIndex { get; set; }
    }

    public class ProductSupplierImport
    {
        public string ArticleNumber { get; set; }
        public string ArticleName { get; set; }
        public float SupplierPrice { get; set; }
        public float SupplierDiscount { get; set; }
        public float Discounted { get; set; }
        public float ShipmentAddon { get; set; }
        public float Other { get; set; }
        public string HS { get; set; }
        public string COO { get; set; }
        public string Barcode { get; set; }
    }
}
