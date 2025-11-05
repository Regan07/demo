using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class PackingListWrapper
    {
    }

    public class PackingListSaveModel
    {
        public int OrderLineId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PackQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ReturnQty { get; set; }
        public string Comments { get; set; }
    }

    public class QuickPickModel
    {
        public int Id { get; set; } // orderoverview_id!
        public int Order_Id { get; set; } // orderoverview_id!
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
        public string BatchNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PackQty { get; set; }
    }

    public class PackingListViewModel : PackingList
    {
        public string PackedByName { get; set; }
        public int ProductCount { get; set; }
    }

    public class PackingListItemModel : PackingListItem
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal NewPackedQty { get; set; }
    }

    public class PackingListItemReportModel
    {
        public int Id { get; set; }
        public int OrderOverviewId { get; set; }
        public string OrderOverview_Description { get; set; }
        public string OrderOverview_Batchnumber { get; set; }
        public string OrderOverview_Number { get; set; }
        public string OrderOverview_Comments { get; set; }
        public int? OrderOverview_UnitId { get; set; }
        public int? OrderOverview_OrderIndex { get; set; }
        public int PackinglistId { get; set; }
        public bool IsPackage { get; set; }
        public int? PackageId { get; set; }
        public int? MainPackageId { get; set; }
        public string ProductUnit_Translations { get; set; }
        public DateTime? Packinglist_DateOn { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal AlreadyPackedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PackedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal RestQty { get; set; }
    }

    public class PackedProductWithNonNegative
    {
        public List<NonNegativeProductInfo> NonNegativeProductInfos { get; set; }
        public List<PackingListSaveModel> PackingListSaveModels { get; set; }
    }

    public class PackingListResponse
    {
        public PackingList PackingList { get; set; }
        public List<NonNegativeProductInfo> NonNegativeProductInfos { get; set; }
        public bool ProcessedRest { get; set; }
    }
}
