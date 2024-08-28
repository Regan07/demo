using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class ProductionOrderWrapper
    {
    }

    public class ProductionOrderView
    {
        public ProductionOrder Order { get; set; }
        public List<ProductionItem> Started_Products { get; set; }
        public List<ProductionItem> Not_Started_Products { get; set; }

        public string SaleOrderCustomerName { get; set; }
        public string SaleOrderNumber { get; set; }
        public string SaleOrderName { get; set; }
        public string SaleOrderSharepointId { get; set; }
        public int? SaleOrderResponsibleId { get; set; }
        public string SaleOrderParticipants { get; set; }
        public int? SaleOrderProjectLeadId { get; set; }
        public int? SaleOrderStatus { get; set; }
    }

    public class ProductionItemSimplified
    {
        public int Id { get; set; }
        public int Product_Id { get; set; }
        public decimal? Quantity { get; set; }
        public List<DTO_ProductionOrderItemSimplifiedModelAndStatus> Items { get; set; }
    }

    public class ProductionItemSimplifiedWithWorkFlowId : ProductionItemSimplified
    {
        public int? Workflow_Id { get; set; }
    }


    public class ProductionItem
    {
        public int Id { get; set; }
        public int Product_Id { get; set; }
        public int? Workflow_Id { get; set; }
        public string Description { get; set; }
        public string Product_Name { get; set; }
        public string Product_Number { get; set; }
        public string Product_Barcode { get; set; }
        public string ProductWorkflowBatchFormat { get; set; }
        public string Unit_Name { get; set; }
        public bool BatchRequired { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quantity { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Remaining_Qty { get; set; }
        public string States { get; set; }
        public bool Is_Generate_WIN { get; set; }
        public List<ProductionOrderItemViewModel> Items { get; set; }
        public int Possible_Warehouse_Id { get; set; }
        public DateTime? Started_On { get; set; }
        public bool IsCopyWin { get; set; }
    }

    public class ProductionOrderItemViewModel : ProductionOrderItem
    {
        public string Product_Name { get; set; }
        public string User_Name { get; set; }
        public string Product_Number { get; set; }
        public string Product_Barcode { get; set; }
        public string ProductBatchNumberFormat { get; set; }
        public string Status_Text { get; set; }
        public DateTime? Completed_At { get; set; }
        public bool Having_Return_Production { get; set; }
        public int ChecklistCount { get; set; }
        public decimal CompletedChecklistPercentage { get; set; }
    }

    public class ProductionProductViewModel : ProductionProduct
    {
        public string Product_Name { get; set; }
        public string Product_Number { get; set; }
    }
    public class ProductionProductImportFromText
    {
        public string Content { get; set; }
    }


    public class ProductionOrderViewByProduct
    {
        public int Order_Id { get; set; }
        public string Order_Number { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }
        public DateTime? Delivery_Date { get; set; }
        public DateTime? Started_Date { get; set; }
        public int Product_Id { get; set; }
        public string Product_Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Ordered { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Produced { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? In_Production { get; set; }
        public string Status { get; set; }
        public string WIN_Number { get; set; }
    }

    public class ProductionOrderViewByInProduction
    {
        public int Order_Id { get; set; }
        public string Order_Number { get; set; }
        public int Product_Id { get; set; }
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }
        public DateTime? Date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? In_Production { get; set; }
        public int Status { get; set; }
        public string Status_Text { get; set; }
        public string User { get; set; }
        public string WIN_Number { get; set; }
    }

    public class ProductionOrderReport
    {
        public ProductionOrder Order { get; set; }

        //public List<RawMaterialViewForProductionOrderReport> RawMaterials { get; set; }
        //public List<Tool> Tools { get; set; }
        public List<ProductionOrderReportPerState> ProductionOrderReportPerStates { get; set; }
        //public List<ProductionOrderPerProduct> Products { get; set; }
    }

    public class DailyProductionRequest
    {
        public List<int> Products { get; set; }
        public List<int> Employess { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }

    public class DailyProductionReport
    {
        public int Product_Id { get; set; }
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }
        public DateTime? Started_On { get; set; }
        public DateTime? Completed_On { get; set; }
        public string Completed_By { get; set; }
        public string WIN_Number { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProducedQty { get; set; }
    }

    public class ProductionOrderReportPerState
    {
        public string State { get; set; }
        public ProductionOrderPerProduct Product { get; set; }
        public DateTime? Started_Date { get; set; }
        public List<RawMaterialViewForProductionOrderReport> RawMaterials { get; set; }
    }

    public class ProductionOrderPerProduct
    {
        public int Product_Id { get; set; }
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Ordered { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Produced { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? In_Production { get; set; }

        //extra info
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Plan_Weight { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Forging_Weight { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Plan_Measure_1 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Plan_Measure_2 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Plan_Measure_3 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Forging_Measure_1 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Forging_Measure_2 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Forging_Measure_3 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Order_Measure_1 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Order_Measure_2 { get; set; }

    }

    public class RawMaterialViewForProductionOrderReport
    {
        public int Product_Id { get; set; }
        public int RawMaterial_Id { get; set; }
        public string RawMaterial_Number { get; set; }
        public string RawMaterial_Name { get; set; }
        public bool Finish { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? In_Production { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Produced { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Rest { get; set; }
        public bool Extradit_Now { get; set; }
        public string Unit { get; set; }
    }

    public class ProductionOrderReportFilter
    {
        public int Order_Id { get; set; }
        public int Product_Id { get; set; }
    }

    public class ProductinOrderItemHistoryWrapper
    {
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }
        public string Product_Description { get; set; }
        public DateTime? Date { get; set; }
        public int Type { get; set; } //1 - normal history , 2 - return production history
        public string History { get; set; }
        public DateTime? Created_On { get; set; }
        public string Order_Number { get; set; }
        public int SalesOrderId { get; set; }
        public string SalesOrderNumber { get; set; }
    }

    public class WinPrintModel
    {
        public int? OrderId { get; set; }
        public string WinNumber { get; set; }
        public int ProductId { get; set; }
    }
}
