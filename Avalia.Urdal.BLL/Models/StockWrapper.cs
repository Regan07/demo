using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class StockWrapper
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string SaleUnitName { get; set; }
        public string Description { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnOrder { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalePrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? CostPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? BasePrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnCustomerOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Available { get; set; }
        public int Total { get; set; }
        public List<int> ListOfWarehouseOrders { get; set; }
        public List<int> ListOfCustomerOrders { get; set; }

        //[JsonConverter(typeof(NumericConverter<float>))]
        //public float MinStock { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }

        public List<StockPerLocation> StocksPerLocation { get; set; }
    }

    public class WarehouseReceivedOrderWrapper
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
        public int OrderItemId { get; set; }
        public string BatchNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DiscountedNOK { get; set; }
    }

    public class WarehouseReceivedOrderWrapperForCost : WarehouseReceivedOrder
    {
        public decimal? SoldQty { get; set; }
    }

    public class FIFOStockValue
    {
        public decimal? StockQty { get; set; }
        public decimal? CostPrice { get; set; }
    }

    public class StockPerLocation
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnOrder { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnCustomerOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }
        public List<ReceivedOrderWrapper> ReceivedOrderWithBatches { get; set; }
        public List<ReceivedOrderWrapper> ReceivedOrderWithSaleOrderReferences { get; set; }
        public List<int> WarehouseOrderIds { get; set; }
    }

    public class StockListFilter : PaginationRequest
    {
        //public string SearchTerm { get; set; }
        public int? Warehouse { get; set; }
        public List<int> WarehouseIds { get; set; }
        public List<int> LocationIds { get; set; }
        public int? ProductId { get; set; }
        public List<int> ProductIds { get; set; }
        public string LocationSearchTerm { get; set; }
        public int? MainSupplier { get; set; }
        public int? GroupId { get; set; }
        public bool? IncludeZeroStock { get; set; }
        //public int Limit { get; set; }
        //public int Offset { get; set; }
        //public int Order { get; set; }
        //public string SortColumn { get; set; }

    }

    public class InventoryRequestModel
    {
        public List<int> WarehouseIds { get; set; }
        public List<int> ProductGroupIds { get; set; }
        public DateTime? ReportDate { get; set; }
        public bool? GroupByProductGroup { get; set; }
    }

    public class InventoryResponseModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalInventory { get; set; }
        public int TotalWarehouses { get; set; }
        public int TotalLocations { get; set; }
        public List<InventoryRecord> InventoryRecords { get; set; }
    }

    public class ProductUsageReportRequestModel
    {
        public List<int> SupplierIds { get; set; }
        public List<int> ProductGroupIds { get; set; }
        public List<int> WarehouseIds { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int? InvoicedFilter { get; set; }
    }

    public class InventoryRecord
    {
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public string ProductGroupName { get; set; }
        public string MainSupplierName { get; set; }
        public string Warehouse { get; set; }
        public string Location { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalInventory { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Difference { get; set; }
    }

    public class AvailableStockItem
    {
        public int ProductId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
    }

    public class OpenOrder
    {
        public int OrderId { get; set; }
        public List<int> OrderOverviewIds { get; set; }
        public bool IsSaleOrder { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? EstimateDeliveryDate { get; set; }
        public string Type { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ProductCostPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ProductSalesPrice { get; set; }
    }

    public class OpenOrderData
    {
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float Qty { get; set; }
    }

    public class ProductUsageResponse
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public string ProductGroupName { get; set; }
        public string MainSupplierName { get; set; }
        public int MainSupplierId { get; set; }
        public string WarehouseName { get; set; }
        public int? WarehouseId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }
        public bool StockItem { get; set; }
        public string SalesUnit { get; set; }
        public string OrderUnit { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PackageQty { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal MinimumQty { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OrderQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal MonthsUsage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostPerUnit { get; set; }

        // 
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sale_Price { get; set; }
    }

    public class WarehouseReservedStockForSaleOrder
    {
        public int OrderId { get; set; }
        public int OrderOverviewId { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
    }

    public class CalculateFIFOPriceModel
    {
        public int OrderOverviewId { get; set; }
        public int SupplierOrderItemId { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
        public string BatchNumber { get; set; }
        public decimal Qty { get; set; }
        public int SupplierId { get; set; }
    }

    public class NonNegativeProductInfo
    {
        public int OrderOverviewId { get; set; }
        public int OrderOverviewIndex { get; set; }
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public decimal? Qty { get; set; }
        public decimal? OnStock { get; set; }
        public string Warehouse { get; set; }
        public string Location { get; set; }
    }
}
