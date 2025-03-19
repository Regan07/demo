using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class WarehouseOrderWrapper
    {

    }

    public class WarehouseOrderReportRequestModel
    {
        public int Id { get; set; }
        public Boolean IncludeLocation { get; set; }
        public Boolean IncludePrices { get; set; }
        public string FileType { get; set; }
        public HtmlContentModel PdfContent { get; set; }
    }

    public class WarehouseOrderReportResponseModel
    {
        public string Filename { get; set; }
        public string Domain { get; set; }
    }

    public class WarehouseOrderItemViewModel : WarehouseOrderItem
    {
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public string ProductName { get; set; }
        public string SupplierNumber { get; set; }
        public string SupplierArticleName { get; set; }
        public string Barcode { get; set; }
        public string UnitName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DiscountedPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; }
        public List<WarehouseItemsReceivedAt> ReceivedLocations { get; set; }
        public List<LocationViewModel> LocationsView { get; set; }
    }

    public class WarehouseOrderItemsModel : WarehouseOrderItem
    {
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public string DefaultLocationName { get; set; }
        public string ProductName { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ProductCostPrice { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ProductSupplierDiscountedPrice { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ProductSupplierCostNOKPrice { get; set; }
        public string? ProductSupplierNumber { get; set; }
        public string Barcode { get; set; }
        public string UnitName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DiscountedPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalPrice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Available { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? MinStock { get; set; }
        public int? StockId { get; set; }
        public bool IsBatch { get; set; }
        public string SupplierCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPrice { get; set; }
        public int SupplierCurrencyId { get; set; }

        public int? SaleOrderNumber { get; set; }
        public string SaleOrderName { get; set; }
        public string SaleProjectName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? AvailableByWarehouse { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SupplierOrderCurrencyExchangeRate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Stock_OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Stock_OnOrder { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Stock_Reserved { get; set; }
    }

    public class WarehouseOrderItemsModelForWeb : WarehouseOrderItemsModel
    {
        public List<WarehouseReceivedOrderViewModel> ReceivedOrders { get; set; }
        public List<WarehouseAdjustOrderViewModel> PickedOrders { get; set; }
        public WarehouseAdjustOrderViewModel AdjustOrder { get; set; }
    }

    public class WarehouseDefaultSupplierAndAddress
    {
        public string DefaultSupplierName { get; set; }
        public CustomerAddress DefaultSupplierAddress { get; set; }
    }
    public class LocationViewModel
    {
        public string Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal StockQty { get; set; }
    }

    public class WarehouseOrderItemsModelForPwa : WarehouseOrderItemsModel
    {
        public List<WarehouseReceivedOrder> ReceivedOrders { get; set; }
        public List<WarehouseAdjustOrder> PickedOrders { get; set; }
        public WarehouseAdjustOrder AdjustOrder { get; set; }
    }

    public class WarehouseReceivedOrderViewModel : WarehouseReceivedOrder
    {
        public string LocationName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? AvailableStockQty { get; set; }
    }
    public class WarehouseItemsReceivedAt
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReceivedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? UnitQty { get; set; }
    }

    public class WarehouseAdjustOrderViewModel : WarehouseAdjustOrder
    {
        public string LocationName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? AvailableStockQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal StockQtyPerBatchNumber { get; set; }
    }
    public class InitialStockWrapper
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
    }

    public class WarehouseOrderItemSaveModel : WarehouseOrderItem
    {
        public List<WarehouseReceivedOrder> ReceivedOrders { get; set; }
        public List<WarehouseAdjustOrder> PickedOrders { get; set; }
        public WarehouseAdjustOrder AdjustOrder { get; set; }
    }

    public class TransferToOwnWarehouse : WarehouseOrder
    {
        public List<QuickLocationChange> TransferOwnProducts { get; set; }
    }

    public class TransferOwnProduct
    {
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public string BatchNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
    }

    public class QuickLocationChange
    {
        public int WarehouseId { get; set; }
        public int ToWarehouseId { get; set; } // For transfer own!
        public int FromLocationId { get; set; }
        public int ToLocationId { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
        public bool SetAsDefaultLocation { get; set; }
        public bool FromCCSheet { get; set; }
        public int CCSheetItemId { get; set; }
        public bool HasReserved { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
        public bool MoveAllReservedQty { get; set; }
    }

    public class ReceivedOrderWrapper
    {
        public string BatchNumber { get; set; }
        public string BatchNumber_Ref { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnCustomerOrder { get; set; }

        public int? SaleOrderId { get; set; }
        public int? SaleOrderNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? UnitCost { get; set; }
    }

    public class WINWrapper
    {
        public int Id { get; set; }
        public string WINNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnStock { get; set; }
        public bool IsDefectProduct { get; set; }
    }

    public class ReceivedWinWrapper
    {
        public string WIN_Number { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnStock { get; set; }
        public bool Is_Defect_Product { get; set; }
    }

    public class Receivable_Order_Item
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }
    }
    public class ProductDefaultLocation : WarehouseLocation
    {
        public int OrderItemId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? OnStock { get; set; }
    }

    public class WarehouseOrderItemWithSupplier : WarehouseOrderItemSaveModel
    {
        public int SupplierId { get; set; }
    }

    public class WarehouseSupplierOrderBulkSaveModel
    {
        public WarehouseOrder WarehouseOrder { get; set; }
        public List<WarehouseOrderItemWithSupplier> Items { get; set; }
        public bool CreateAndSendMail { get; set; }
    }

    public class OverviewBackOrder
    {
        public int OrderId { get; set; }
        public int OrderItemId { get; set; }
        public decimal? OrderedQty { get; set; }
        public string Comments { get; set; }
        public decimal? NetPrice { get; set; }
    }

    public class StockPickFilter
    {
        public List<int> SaleOrderIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> WarehouseIds { get; set; }
    }

    public class SupplierOrderCustomerAndContact
    {
        public int CustomerId { get; set; }
        public List<Contact> Contacts { get; set; }
    }

    public class StockPickReport
    {
        public int SaleOrderId { get; set; }
        public int SaleOrderNumber { get; set; }
        public string SaleOrderCustomerName { get; set; }
        public string SaleOrderSharepointId { get; set; }
        public string SaleOrderParticipant { get; set; }
        public int SaleOrderLeadId { get; set; }
        public int SaleOrderResponsible { get; set; }
        public int SaleOrderStatus { get; set; }
        public List<StockPickReportProduct> Products { get; set; }
    }

    public class StockPickReportProduct
    {
        public int ProductId { get; set;}
        public int OrderItemId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public decimal? Qty { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
    }

    public class BatchExistsWrapper
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public decimal? OnStock { get; set; }
    }

    public class StockPickReportForMail : StockPickReportProduct
    {
        public int SaleOrderId { get; set; }
        public int SaleOrderNumber { get; set; }
        public string SaleOrderCustomerName { get; set; }
        public string SaleOrderSharepointId { get; set; }
        public string SaleOrderParticipant { get; set; }
        public int SaleOrderLeadId { get; set; }
        public int SaleOrderResponsible { get; set; }
        public int SaleOrderStatus { get; set; }
        public string WarehouseResponsibleMail { get; set; }
        public string WarehouseNotificationMail { get; set; }
    }
}
