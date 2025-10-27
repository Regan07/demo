using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{

    public class InvoiceViewModel : Invoice
    {
        public int? ReminderSentCount { get; set; }
    }


    public class InvoicePaginationModel : Invoice
    {
        public int Total { get; set; }
        public int Order_Number { get; set; }
        public bool? IsParentInvoice { get; set; }
        public string PartialCreditOrders { get; set; }
        public string Order_Name { get; set; }
        public int? Order_Project_Id { get; set; }
        public int? Order_InvoiceCurrencyId { get; set; }
        public int? Order_Type_Id { get; set; }
        public string Order_Type_Name { get; set; }
        public int? Order_Department_Id { get; set; }
        public int? Order_Responsible_Id { get; set; }
        public string Order_Department_Name { get; set; }
        public string ProjectLead_Name { get; set; }
        //public string ProjectLead_DepartmentIds { get; set; }
        public string MailId { get; set; }
        public string MailStatus { get; set; }
        public string Smtp2GoMessage { get; set; }
        public DateTime? MailStatusUpdatedAt { get; set; }
        public string EquipmentSerialNumbers { get; set; }

        //
        public int? ReminderSentCount { get; set; }

    }

    public class InvoiceReportPaginationModel : Invoice
    {
        public int Total { get; set; }
        public int Order_Number { get; set; }
        public string Order_Name { get; set; }
        public string Currency { get; set; }
        public int? Order_Project_Id { get; set; }
        public int? Order_Type_Id { get; set; }
        public int? Order_InvoiceCurrencyId { get; set; }
        public string Order_Type_Name { get; set; }
        public int? Order_Department_Id { get; set; }
        public int? Order_Responsible_Id { get; set; }
        public string Order_Department_Name { get; set; }
        public string ProjectLead_Name { get; set; }
        public string EquipmentSerialNumbers { get; set; }
        public decimal? DG_Sum_Nok { get; set; }
        public decimal? Total_Sum_Nok { get; set; }
        public decimal? ExchangeRate { get; set; }

    }

    public class InvoiceReportModelPerInvoiceRow : InvoiceReportPaginationModel
    {
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }
        public decimal? Product_Qty { get; set; }
        public decimal? Product_Sum_Ex_Vat { get; set; }
        public decimal? Product_Sum_Inc_Vat { get; set; }
        public decimal? Product_Sum_Ex_Vat_Nok { get; set; }
        public decimal? Product_Sum_Inc_Vat_Nok { get; set; }
        public int? Product_Sales_Account { get; set; }
    }
}
