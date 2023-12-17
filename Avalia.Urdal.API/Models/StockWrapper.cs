using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class StockWrapper
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        public decimal OnStock { get; set; }
        public decimal OnOrder { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? BasePrice { get; set; }
        public decimal? OnCustomerOrder { get; set; }
        public decimal? Available { get; set; }
        public int Total { get; set; }
        public List<int> ListOfWarehouseOrders { get; set; }
        public List<int> ListOfCustomerOrders { get; set; }
        //public float MinStock { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }

        public List<StockPerLocation> StocksPerLocation { get; set; }
    }

    public class StockPerLocation
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public decimal OnStock { get; set; }
        public decimal OnOrder { get; set; }
        public decimal OnCustomerOrder { get; set; }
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
        public int? ProductId { get; set; }
        //public int Limit { get; set; }
        //public int Offset { get; set; }
        //public int Order { get; set; }
        //public string SortColumn { get; set; }

    }

    public class InventoryRequestModel
    {
        public List<int> WarehouseIds { get; set; }
        public List<int> ProductGroupIds { get; set; }
        public bool? GroupByProductGroup { get; set; }
    }

    public class InventoryResponseModel
    {
        public decimal TotalInventory { get; set; }
        public int TotalWarehouses { get; set; }
        public int TotalLocations { get; set; }
        public List<InventoryRecord> InventoryRecords { get; set; }
    }

    public class InventoryRecord
    {
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public string ProductGroupName { get; set; }
        public string MainSupplierName { get; set; }
        public string Warehouse { get; set; }
        public string Location { get; set; }
        public decimal Available { get; set; }
        public decimal CostPrice { get; set; }
        public decimal TotalInventory { get; set; }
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
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public decimal Qty { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? EstimateDeliveryDate { get; set; }
        public string Type { get; set; }
    }

    public class OpenOrderData
    {
        public int Id { get; set; }
        public float Qty { get; set; }
    }

    public class ProductUsageResponse
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public string ProductGroupName { get; set; }
        public string MainSupplierName { get; set; }
        public decimal Available { get; set; }
        public bool StockItem { get; set; }
        public string SalesUnit { get; set; }
        public string OrderUnit { get; set; }
        public decimal PackageQty { get; set; }
        public decimal MinimumQty { get; set; }
        public decimal OrderQty { get; set; }
        public decimal MonthsUsage { get; set; }
    }

    public class WarehouseReservedStockForSaleOrder
    {
        public int OrderId { get; set; }
        public int OrderOverviewId { get; set; }
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
        public decimal OnStock { get; set; }
    }
}
