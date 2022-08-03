using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class OrderOverviewViewModel
    {
        public int Id { get; set; }

        public int Order_Id { get; set; }

        public int Entry_Type { get; set; }

        public int Entry_Id { get; set; }

        public string Number { get; set; }

        public string Description { get; set; }

        public decimal? Qty { get; set; }

        public decimal? To_Invoice { get; set; }

        public decimal? Net_Price { get; set; }

        public decimal? Base_Price { get; set; }

        public int? Unit_Id { get; set; }

        public decimal? Discount { get; set; }

        public decimal? Vat { get; set; }

        public decimal? Sum_Ex_Vat { get; set; }

        public decimal? Price { get; set; }

        public decimal? Cost { get; set; }

        public decimal? DB { get; set; }

        public decimal? DG { get; set; }

        public int? Invoice_Id { get; set; }

        public bool? Is_Excluded { get; set; }
        public bool? Is_Excluded_From_Invoice { get; set; }

        public int? Order_Index { get; set; }

        public string Comments { get; set; }

        public bool? Is_Parent_Row { get; set; }

        public int? Parent_Row { get; set; }

        public bool? Is_Akonto { get; set; }

        public decimal? Entered_Qty { get; set; }

        public bool? Is_Hour_Or_UsedProduct { get; set; }

        public string Color { get; set; }
        public string Invoiced { get; set; }
        public DateTime? Created_On { get; set; }
        public int? Created_By { get; set; }
        public  DateTime? Modified_On { get; set; }
        public int? Modified_By { get; set; }
        public  int? Invoice_Item_Id { get; set; }
        public  int? Product_Id { get; set; }
        public  bool? Is_Rate { get; set; }
        public bool? IsTaxRow { get; set; }
        public int? RelatedTaxProductRowId { get; set; }
        public string CreatedByInitial { get; set; }
        public string ModifiedByInitial { get; set; }
        public string UnitName { get; set; }
        public int? Supplier_InvoiceId { get; set; }
        public string Supplier_InvoiceNumber { get; set; }
        public decimal? Earning_Percentage { get; set; }
        public bool? StockAdjusted { get; set; }
        public bool? IsFreight { get; set; }
        public int? WarehouseId { get; set; }
        public int? LocationId { get; set; }
        public string BatchNumber { get; set; }
        public int? SupplierId { get; set; }
        public bool? IsPackage { get; set; }
        public bool? QtyAdjusted { get; set; }
        public decimal? OriginalQty { get; set; }
        public int? SupplierOrderId { get; set; }
        public int? SupplierOrderItemId { get; set; }

        public string SupplierName { get; set; }
        public bool BatchRequired { get; set; }
    }
}
