using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderHourReport
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public string OrderType{ get; set; }
        public DateTime? OrderDate{ get; set; }
        public string CustomerName { get; set; }
        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public int? Status { get; set; }
    }

    public class HourReportsByWorkType : OrderHourReport
    {
        public string WorkTypeName { get; set; }
        public string WorkType_Ext_Salary_Code { get; set; }
        public List<HoursInDetail> Hours { get; set; }
        public string ProjectNumber { get; set; }
        public string ProjectName{ get; set; }
    }

    public class HourReportsByOrder : OrderHourReport
    {
        public List<HoursInDetail> Hours { get; set; }
    }

    public class HourReportsByEmployee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Employee_Number { get; set; }
        public List<HourReportsByWorkType> Orders { get; set; }
    }

    public class HourReportsByEmployeeForTripletexExport
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Employee_Number { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string WorkType_Name { get; set; }
        public string WorkType_Ext_Salary_Code { get; set; }
        public string Comments { get; set; }
        public decimal Amount { get; set; }
        public List<string> Projects { get; set; }
        public string DepartmentCode { get; set; }
        public decimal Rate { get; set; }
        public decimal Quantity { get; set; }
    }

    public class HourReportsByEmployeeDepartment : HourReportsByEmployeeForTripletexExport
    {
        public string Employee_Department_Name { get; set; }
        public string Employee_Department_Number { get;set; }

        public string WorkTypeName { get; set; }

        public int? Order_Id { get; set; }
        public string Order_Number { get; set; }
        public string Order_Department_Name { get; set; }
        public string Order_Department_Number { get; set; }
    }

    public class HourReportsByEmployeeDepartmentPivot : HourReportsByEmployeeForTripletexExport
    {
        public string Employee_Department_Name { get; set; }
        public string Employee_Department_Number { get; set; }

        public string WorkTypeName { get; set; }

        public List<HourReportByEmployeeDepartmentPerPivot> OrderDepartmentPivots { get; set; }
    }

    public class HourReportByEmployeeDepartmentPerPivot
    {
        public string DepartmentName { get; set; }
        public decimal Amount { get; set; }
    }

    public class HourReportsByCustomer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<HourReportsByWorkType> Orders { get; set; }
    }

    public class HourReportsByProject
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int ProjectNumber { get; set; }
        public List<HourReportsByWorkType> Orders { get; set; }
    }

    public class OrderReportRequestModel
    {
        public List<int> Customers { get; set; }
        public List<int> DepartmentIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }

        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTo { get; set; }

        public DateTime? OrderItemCreatedFrom { get; set; }
        public DateTime? OrderItemCreatedTo { get; set; }
        public DateTime? OrderItemInvoicedFrom { get; set; }
        public DateTime? OrderItemInvoicedTo { get; set; }
        public List<int> Status { get; set; }
        public int? Category_Id { get; set; }
        public int? Type_Id { get; set; }
        public int? CreatedBy { get; set; }
        public int? Project_Id { get; set; }
        public int? Order_Id { get; set; }
        public List<int> Projects { get; set; }
        public List<int> EquipmentIds { get; set; }
        public bool? Include_Sub_Project { get; set; }
        public List<string> Columns { get; set; }
        public int? ProjectLeadId { get; set; }
        public int? Responsible_Id { get; set; }
        public int? Standard_Id { get; set; }

        public bool ShowOnlyRowsWithVat0 { get; set; }
    }

    public class OrderReportResult
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }

        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string ResponsibleName { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public string ProjectLeadName { get; set; }
        public int? Status { get; set; }

        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Phone { get; set; }
        public string Department_Name { get; set; }
        public string FieldofExpertise_Name { get; set; }
        public string DepartmentName { get; set; }
        public string BuildingName { get; set; }
        public string EquipmentFabricateName { get; set; }
        public string EquipmentModelName { get; set; }
        public string EquipmentCategoryName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalHours { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal HoursCost { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal CostOfUnImportedSupplierInvoices { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal MaterialCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PickedMaterialCost { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Invoiced_Excl_Vat { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Invoiced_Incl_Vat { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Uninvoiced_Cost { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Cost { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Earning { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalCostOnlySupplierInvoiceAndHours { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Db { get; set; }



        //public List<ProductView> Products { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal KickBack {  get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedByInitial { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UnInvoiced_Excl_Vat { get; set; }
        public string OrderTypeName { get; set; }
        public string OrderEquipmentsNumber { get; set; }

        public string ProjectName { get; set; }
        public int? ProjectNumber { get; set; }
        public int? Project_Id { get; set; }
        public string Currency {  get; set; }

        //

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Invoiced_Excl_Vat_Nok { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Invoiced_Incl_Vat_Nok { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UnInvoiced_Excl_Vat_Nok { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Cost_Nok { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Earning_Nok { get; set; }
    }

    public class OrderProductRequest
    {
        public List<int> Products { get; set; }
        public List<string> ProductTypes { get; set; }
        public int Customer { get; set; }
        public int Order { get; set; }
        public List<int> DepartmentIds { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public List<string> SelectedColumns { get; set; }
        public bool ShowOnlyUnInvoiced { get; set; }
        public int? InvoicedFilter { get; set; }
        public bool SaveReport { get; set; }
        // public bool? InvoicedOnly { get; set; }
        public string Locale { get; set; }
        public int? ProjectLeadId { get; set; }
        public int? AddedById { get; set; }
    }

    public class OrderProductReportResultView
    {
        public List<OrderOverviewReportOrder> Orders { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_UsedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Db { get; set; }
    }

    public class OrderOverviewReportOrder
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
        public List<OrderOverviewReportProduct> OrderProducts { get; set; }
    }

    public class OrderOverviewReportProduct
    {
        public int Id { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public DateTime? UsedDate { get; set; }
        public string UsedBy { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UsedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Db { get; set; }
    }
}
