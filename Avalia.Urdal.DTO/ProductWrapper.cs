using System;
using System.Collections.Generic;
using System.Text;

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
        public float ProductMinQty { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
        public float OnStock { get; set; }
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
        public float PickedQty { get; set; }
    }

    public class ProductSupplierOrder
    {
        public string Number { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public float ReceivedQty { get; set; }
        public DateTime? OrderDate { get; set; }
    }

    public class ProductByOrder
    {
        public int Id { get; set; }
        public float OrderedQty { get; set; }
        public float ReceivedQty { get; set; }
        public float PickedQty { get; set; }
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
        public string Type { get; set; }
        public int? ProductGroupId { get; set; }
        public int? UnitId { get; set; }
        public bool? IsActive { get; set; }
        public bool? StockItem { get; set; }
        public bool? InventoryItem { get; set; }
        public bool? CertificateRequired { get; set; }
        public string HS { get; set; }
        public string COO { get; set; }
        public float? CostPrice { get; set; }
        public float? GrosMargin { get; set; }
        public float? SalesPrice { get; set; }
        public DateTime? PriceValidFrom { get; set; }
        public int? VATId { get; set; }
        public int? SalesAccountId { get; set; }
        public float? Available { get; set; }
        public float? MinStock { get; set; }
        public float? OrderQty { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Thickness { get; set; }
        public float? Weight { get; set; }
        public float? Radius { get; set; }
        public float? Area { get; set; }
        public float? MinLength { get; set; }
        public float? MinWidth { get; set; }
        public float? MinThickness { get; set; }
        public float? MaxLength { get; set; }
        public float? MaxWidth { get; set; }
        public float? MaxThickness { get; set; }
        public bool IsPackage { get; set; }
        public string Image { get; set; }
        public string SharePoint_Link { get; set; }
        public string SharePoint_Id { get; set; }
        public bool BatchRequired { get; set; }
        public string Barcode { get; set; }

        public string ProductGroupName { get; set; }
        public string ProductGroupNumber { get; set; }
        public virtual float? SalesPriceIncVat { get; set; }
        public int Total { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }
        public string AlternativeProductNumber_1 { get; set; }
        public string AlternativeProductNumber_2 { get; set; }
        public float? SupplierPrice { get; set; }
    }

    public class ProductEarningAndDiscount
    {
        public decimal? EarningPercentageValue { get; set; }
        public decimal? DiscountPercentageValue { get; set; }
    }
}
