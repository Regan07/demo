using System;

namespace Avalia.Urdal.DTO
{
    /// <summary>
    /// DTO for OrderOverview items specifically for ERP sync operations.
    /// Contains only the properties needed for PowerOffice/external system integration.
    /// </summary>
    public class OrderOverviewForERPSync
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Description { get; set; }
        public decimal? Qty { get; set; }
        public decimal? Base_Price { get; set; }
        public decimal? Net_Price { get; set; }
        public decimal? Price { get; set; }
        public int? SaleAccountId { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Vat { get; set; }
        public int? Product_Id { get; set; }
        public string VatCode { get; set; }
        public decimal? Cost { get; set; }
        public string SaleAccountNumber { get; set; }
        public int? CostAccountId { get; set; }
        public int? CostAccountNumber { get; set; }
        public int? CostAccount2Id { get; set; }
        public int? WarehouseCostAccountNumber { get; set; }
        public int? EquipmentIdFromOrderLine { get; set; }
        public int? DepartmentIdFromOrderLine { get; set; }
    }
}
