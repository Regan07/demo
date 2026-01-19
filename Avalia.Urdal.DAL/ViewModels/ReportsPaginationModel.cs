using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ReportsPaginationModel
    {
        
    }

    public class ProductUsageLocationWithNoStockResult
    {
        public string LocationName { get; set; }
        public string WarehosueName { get; set; }
        public int WarehouseId { get; set; }
        public int LocationId { get; set; }
    }



    public class DrainFillReportsResult : DrainFill
    {
        public string UserName { get; set; }
        public int Customer_Id { get; set; }
        public int? Equipment_CustomerId { get; set; }
        public string Equipment_CustomerName { get; set; }
        public int Equipment_Id { get; set; }
        public string Equipment_Machine { get; set; }
        public string Equipment_Serial_Number { get; set; }
        public string DrainProduct_Name { get; set; }
        public string FillProduct_Name { get; set; }
    }

    public class OrderRentalEquipmentReportResult : OrderRentalEquipment
    {
        public string Equipment_Serial_Number { get; set; }
        public string Equipment_Machine { get; set; }
        public string Equipment_Type { get; set; }
        public string Equipment_Model { get; set; }
        public string Equipment_Fabricate { get; set; }
        public string Order_Name { get; set; }
        public int? Order_Number { get; set; }
        public string RentalInvoiceType { get; set; }
        public string Customer_Name { get; set; }
        public DateTime? ReportStartDate { get; set; }
        public DateTime? ReportEndDate { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? PricePerRental { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RentalDays { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total { get; set; }

    }
    public class CustomerCallHistoryReportResult : CustomerCallHistory
    {
        public string Customer_Name { get; set; }
        public string Lead_Name { get; set; }
        public string User_Name { get; set; }
        public string Lead_Status_Before_Name { get; set; }
        public string Lead_Status_After_Name { get; set; }
        public string Lead_Status_After_Color { get; set; }
        public DateTime? LastMailSentAt { get; set; }

    }

    public class OrderOverviewSaleReportResult
    {
        public int SaleAccountId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sum_Ex_Vat { get; set; }
        public decimal? Total_Sum_Incl_vat { get; set; }
        public decimal? TotalCost { get; set; }
        public string SaleAccountName { get; set; }
        public string SaleAccountNumber { get; set; }
        public int? InvoiceId { get; set; }
        public int? InvoiceNumber { get; set; }
        public string PowerOfficeDepartment_Name { get; set; }
        public string PowerOfficeDepartment_Code { get; set; }
        public int? Order_PowerOfficeDepartmentCodeId { get; set; }

    }

    public class OrderOverviewProvisionReportResult
    {
        public int ItemId { get; set; }
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public string OrderNumber { get; set; }
        public int OrderDepartmentId { get; set; }
        public string OrderDepartment { get; set; }
        public int OrderStatus { get; set; }
        public DateTime Created_On { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeDepartment { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public int Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Net_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sum_Ex_Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? EmployeeKickback { get; set; }
        public DateTime? Item_Created_On { get; set; }
    }
    public class EquipmentKickbackReportRequest
    {
        public List<int> CustomerIds { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> TypeIds { get; set; }
        public List<int> Fabricates { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? KickBackFrom { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? KickBackTo { get; set; }
        public bool? IsKickback { get; set; }
    }

    public class EquipmentKickbackReportShareModel : EquipmentKickbackReportRequest
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class EquipmentKickbackResult
    {
        public int Id { get; set; }
        public string EquipmentName { get; set; }
        public string CustomerName { get; set; }
        public string SerialNumber { get; set; }
        public int? FabricateId { get; set; }
        public string FabricateName { get; set; }
        public int? TypeId { get; set; }
        public string TypeName { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Kickback { get; set; }

    }

    public class MailHistoryByMailTemplatesReportResult : MailSentHistory
    {
        public string MailTemplateName { get; set; }
        public string TemplateColor { get; set; }
    }
}
