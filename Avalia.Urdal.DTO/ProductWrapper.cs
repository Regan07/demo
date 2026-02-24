using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{
    public class ProductWrapper
    {
        public IEnumerable<ProductStockInfo> ProuductInfo { get; set; }
        public IEnumerable<ProductCustomerOrder> CustomerOrders { get; set; }
        public IEnumerable<ProductSupplierOrder> SupplierOrders { get; set; }
    }

    public class ProductStockInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductHS { get; set; }
        public string ProductCOO { get; set; }
        public string ProductBarcode { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductMinQty { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
        public string WarehouseName { get; set; }
        public string LocationName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierArtNumber { get; set; }
    }

    public class ProductCustomerOrder
    {
        public string Number { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string CustomerName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PickedQty { get; set; }
    }

    public class ProductSupplierOrder
    {
        public string Number { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReceivedQty { get; set; }
        public DateTime? OrderDate { get; set; }
    }

    public class ProductByOrder
    {
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OrderedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReceivedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PickedQty { get; set; }
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string UnitName { get; set; }
    }



    public class ProductPaginationModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public int? ProductGroupId { get; set; }
        public int? UnitId { get; set; }
        public string SaleUnitName { get; set; }
        public bool? IsActive { get; set; }
        public bool? StockItem { get; set; }
        public bool? InventoryItem { get; set; }
        public bool? CertificateRequired { get; set; }
        public string HS { get; set; }
        public string COO { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GrosMargin { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPrice { get; set; }
        public DateTime? PriceValidFrom { get; set; }
        public int? VATId { get; set; }
        public int? SalesAccountId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Available { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MinStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OrderQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Length { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Width { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Thickness { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Weight { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Radius { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Area { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MinLength { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MinWidth { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MinThickness { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MaxLength { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MaxWidth { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MaxThickness { get; set; }
        public bool IsPackage { get; set; }
        public string Image { get; set; }
        public string SharePoint_Link { get; set; }
        public string SharePoint_Id { get; set; }
        public bool BatchRequired { get; set; }
        public string Barcode { get; set; }

        public string ProductGroupName { get; set; }
        public string ProductGroupNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPriceIncVat { get; set; }
        public int Total { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SupplierPrice { get; set; }
        public string SalesAccountName { get; set; }
        public string SalesAccountNumber { get; set; }
        public int? CostAccountId { get; set; }
        public string CostAccountNumber { get; set; }
        public string CostAccountName { get; set; }
        public int? IsFavorite { get; set; }
        public int? CategoryId { get; set; }
        public string ProductCategoryName { get; set; }
    }

    public class ProductEarningAndDiscount
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? EarningPercentageValue { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DiscountPercentageValue { get; set; }
    }
}
