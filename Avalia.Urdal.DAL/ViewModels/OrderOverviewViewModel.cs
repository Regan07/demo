using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderOverviewViewModel : OrderOverview
    {
        public string Invoiced { get; set; }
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

        public int? PackingListId { get; set; }
        public int? PackingListNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float Product_OnStock { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float? Product_Reserved { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Product_Akonto { get; set; }
        public int? ProductWorkflowId { get; set; }
        public DateTime? PackedOn { get; set; }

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
        public decimal? PackedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Product_Available { get; set; }
    }

    public class OrderOverviewViewModelForRentalApprovalPage : OrderOverviewViewModel
    {
        public virtual string OrderRentalProductType { get; set; }
        public virtual string RentalTypeTranslationKey { get; set; }
    }
}
