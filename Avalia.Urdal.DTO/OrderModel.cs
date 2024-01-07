using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{
    public class OrderModel
    {
    }

    public class SupplierOrderModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Status { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReceivedQty { get; set; }
        public DateTime OrderDate { get; set; }
        public int Total { get; set; }
    }

    public class TransferOrderModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public DateTime OrderDate { get; set; }
        public string SourceWarehouse { get; set; }
        public string DestWarehouse { get; set; }
        public string Status { get; set; }
        public int Total { get; set; }
    }

    public class AdjustmentOrderModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public DateTime OrderDate { get; set; }
        public string WarehouseName { get; set; }
        public string Qty { get; set; }
        public string Status { get; set; }
        public int Total { get; set; }
    }

    public class PcKasseSalesDashboard
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sales { get; set; }
        public string Label { get; set; }
    }

    public class PcKasseDashboard
    {
        public IEnumerable<PcKasseSalesDashboard> SalesByEmployees { get; set; }
        public IEnumerable<PcKasseSalesDashboard> SalesByProductGroup { get; set; }
        public IEnumerable<PcKasseSalesDashboard> SalesByProducts { get; set; }
    }
}
