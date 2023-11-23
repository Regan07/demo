using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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
        public decimal SupplierDiscount { get; set; }
        public int SupplierId { get; set; }
        public bool IsMainSupplier { get; set; }
        public decimal CostPriceNok { get; set; }
        public decimal OnCustomerOrder { get; set; }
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
        public string NameWithNumber { get; set; }
        public string ProductNumber { get; set; }
        public string SupplierName { get; set; }
        public int PaddingIndex { get; set; }
    }

    public class OverviewNestedPackageView : ProductSearchModel
    {
        public int ProductGroupId { get; set; }
        public decimal? Earning_Percentage { get; set; }
        public decimal? Discount { get; set; }
        public int? WarehouseId { get; set; }
        public int? LocationId { get; set; }
        public List<ProductInStockModel> Warehouses { get; set;}
        public List<ProductInStockModel> Locations { get; set;}
        public List<ReceivedOrderWrapper> BatchNumbers { get; set;}
    }

    public class ProductSupplierImport
    {
        public string ArticleNumber { get; set; }
        public string ArticleName { get; set; }
        public decimal SupplierPrice { get; set; }
        public decimal SupplierDiscount { get; set; }
        public decimal Discounted { get; set; }
        public decimal ShipmentAddon { get; set; }
        public decimal Other { get; set; }
        public string HS { get; set; }
        public string COO { get; set; }
        public string Barcode { get; set; }
    }
}
