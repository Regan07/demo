using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class OrdersTotal
    {
        public int CustomerOrderTotal { get; set; }
        public int SupplierOrderTotal { get; set; }
        public int TransferOrderTotal { get; set; }
        public int AdjustmentOrderTotal { get; set; }
        public int CCSheetTotal { get; set; }
        public int StoreSaleTotal { get; set; }
    }

    public class OrdersOnBulkSave
    {
        public Customer Customer { get; set; }
        public OrderWrapper Order { get; set; }
        public List<OrderLineWrapper> OrderProduct { get; set; }
    }

    public class OrderWrapper
    {
        public Order Order { get; set; }
        public virtual string EmployeeEmail { get; set; }
    }

    public class OrderLineWrapper
    {
        public OrderProduct OrderProduct { get; set; }
        public virtual string EmployeeEmail { get; set; }
        public virtual decimal VatPercentage { get; set; }
    }

    public class ProductionOrderProductReportResult
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public int? Status { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public string ProductGroup { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UsedQty { get; set; }
        public DateTime? UsedDate { get; set; }
        public string UsedBy { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Db { get; set; }
    }

    public class CordelOrderSyncDate
    {
        public DateTime CordelOrderSyncTillDate { get; set; }
    }

    public class ProductionOrderProductRequest
    {
        public List<int> Products { get; set; }
        public List<int> ProductGroups { get; set; }
        public int Order { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }

    public class AddHistoryForOrder
    {
        public int OrderId { get; set; }
        public string Comments { get; set; }
    }

    public class OrderOverviewStockWrapper : OrderOverview
    {
        public decimal QtyAlias { get; set; }
    }
}
