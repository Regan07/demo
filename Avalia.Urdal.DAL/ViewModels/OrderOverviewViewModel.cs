using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderOverviewViewModel : OrderOverview
    {
        public string Invoiced { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string CreatedByInitial { get; set; }
        public string CreatedByName { get; set; }
        public string ModifiedByInitial { get; set; }
        public string ModifiedByName { get; set; }
        public string UnitName { get; set; }
        public string UnitTranslations { get; set; }
        public string SupplierName { get; set; }
        public string WarehouseName { get; set; }
        public string WarehouseLocationName { get; set; }
        public bool BatchRequired { get; set; }
        public bool? Equipment { get; set; }
        public bool? IsEquipmentCreated { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Product_OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float? Product_Reserved { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Product_Akonto { get; set; }
        public string Product_HS { get; set; }
        public string Product_COO { get; set; }
        public int? ProductWorkflowId { get; set; }
        public int? CopiedToOrderNumber { get; set; }
        public DateTime? SupplierInvoiceDate { get; set; }
        public string ProductGroupName { get; set; }
        public string ExpenseTitle { get; set; }
        public string ExpenseSharePointId { get; set; }
        public string SupplierArticleNumber { get; set; }

        public int? SaleAccountNumber { get; set; }
        public int? CostAccountNumber { get; set; }
        public bool? StockItem { get; set; }
        public bool? IsGenerateWIN { get; set; }
        public bool? IsOpenStructure { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? ProductCostPrice { get; set; }
        public string CurrencyName { get; set; }
        public string FieldOfExpertise_Name { get; set; }
       
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Product_Available { get; set; }
        public string PackingListData { get; set; }
        public decimal? TotalPackedQty { get; set; }
        public List<OrderOverviewWithPackModel> PackingListDataModel { get; set; }
        public Hour? Hour { get; set; }
        public string Equipment_Number { get; set; }
        public string Equipment_Machine { get; set; }
        public string Equipment_SerialNumber { get; set; }
        public string PO_Department_Code { get; set; }
        public string PO_Department_Name { get; set; }
        public bool IsPostedToPowerOffice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CalculatedDistance { get; set; }

        public bool HasAlternatives { get; set; }
    }

    public class CustomerOverviewModel : OrderOverviewViewModel
    {
        public int? OrderNumber { get; set; }
        public string OrderName { get; set; }
        public int? Total { get; set; }
        public bool? IsFixedPriceOrder { get; set; }
    }

    public class OrderOverviewViewModelForRentalApprovalPage : OrderOverviewViewModel
    {
        public virtual string OrderRentalProductType { get; set; }
        public virtual string RentalTypeTranslationKey { get; set; }
    }

    public class OrderOverviewWithPackModel
    {
        public int? PackingListId { get; set; }
        public int? PackingListNumber { get; set; }
        public decimal? PackedQty { get; set; }
        public DateTime? PackedOn { get; set; }
    }
}
