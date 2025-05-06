using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class CCSheetWrapper
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public bool HavingConflict { get; set; }
        public string Status { get; set; }
        public int EditCount { get; set; }
        public string Type { get; set; }
        public List<CCSheetItemModel> Stocks { get; set; }

        public string Comments { get; set; }
        public User ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string ProductGroupIds { get; set; }
        public List<string> ProductGroupNames { get; set; }

        public string LocationIds { get; set; }
        public List<string> LocationNames { get; set; }
    }

    public class CCSheetListModel : CCSheet
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Difference { get; set; }
        public string WarehouseName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Counted { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Counted { get; set; }
        public string Type { get; set; }
    }

    public class CCSheetItemModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string BatchNumber { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductBarcode { get; set; }
        public bool ProductHasBatch { get; set; }
        public string ProductUnit { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal OnStock { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Counted { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? SalesPrice { get; set; }
        public string ProductGroupNumber { get; set; }
        public string ProductGroupName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductCostPrice { get; set; }
    }

    public class CCSheetItemViewModel : CCSheetItem
    {
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductBarcode { get; set; }
        public bool ProductHasBatch { get; set; }
        public string ProductUnit { get; set; }
        public string LocationName { get; set; }
        public string ProductGroupNumber { get; set; }
        public string ProductGroupName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductCostPrice { get; set; }
    }

    public class CCSheetSaveModel
    {
        public int SheetId { get; set; }
        public List<CCSheetItem> Stocks { get; set; }
    }

    public class CCSheetSaveCountedModel
    {
        public CCSheetItem CCSheetItem { get; set; }
        public bool AllCounted { get; set; }
    }

    public class CreateAdjustmentOrderModel
    {
        public int CCSheetId { get; set; }
        public WarehouseOrder Order { get; set; }
        public List<WarehouseOrderItemsModel> OrderItems { get; set; }
    }

    public class SaveAdjustmentOrderModel
    {
        public int CCSheetId { get; set; }
        public WarehouseOrder Order { get; set; }
        public List<WarehouseOrderItemSaveModel> OrderItems { get; set; }
    }

    public class CheckHavingInCompleteCCSheetModel
    {
        public List<int> ProductGroupIds { get; set; }
        public List<int> LocationIds { get; set; }
    }
    public class Excel_File_Options
    {
        public string FileName { get; set; }
    }
    public class CCSheetItemsFilter
    {
        public int ProductId { get; set; }
        public string ProductSearchTerm { get; set; }
        public string LocationName { get; set; }
        public int LocationId { get; set; }
        public string BatchNumber { get; set; }
    }
}
