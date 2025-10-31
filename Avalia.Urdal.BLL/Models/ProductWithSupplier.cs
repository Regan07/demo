using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DAL.ViewModels;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductWithSupplier
    {
        public Product product { get; set; }
        public ProductSupplier supplier { get; set; }
    }

    public class UpdateProductMainSupplierResultModel
    {
        public bool IsPriceUpdateHistoryAdded { get; set; }
        public ProductSupplier ProductSupplier { get; set; }
    }

    public class ProductWithWorkflowWIN : Product
    {
        public bool ProductWorkflow_Is_Generate_Win { get; set; }
        public decimal? UnitQty { get; set; }
        public int? UnitMatrixId { get; set; }
        public decimal? MinQty { get; set; }
    }


    public class PackageProduct
    {
        public string SupplierCurrency { get; set; }
        public int? SupplierCurrencyId { get; set; }
        public ProductWithWorkflowWIN Product { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SupplierDiscount { get; set; }
        public int SupplierId { get; set; }
        public string SupplierNumber { get; set; }
        public bool IsMainSupplier { get; set; }
        public string DefaultLocation { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostPriceNok { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnCustomerOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnOrderQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStockQty { get; set; }
        public string SupplierArticleNumber { get; set; }
        public List<UnitMatrixViewModel> UnitMatrices { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? ProductCostPriceNOK { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SupplierOrderCurrencyExchangeRate { get; set; }

        public int? SaleOrderNumber { get; set; }
        public int SaleOrderId { get; set; }
        public int SaleOrderItemId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SaleOrderQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SuggestQty { get; set; }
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
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Earning_Percentage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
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
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SupplierPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SupplierDiscount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Discounted { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ShipmentAddon { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Other { get; set; }
        public string HS { get; set; }
        public string COO { get; set; }
        public string Barcode { get; set; }
    }
}
