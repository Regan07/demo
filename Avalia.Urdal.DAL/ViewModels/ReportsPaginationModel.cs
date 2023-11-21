using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ReportsPaginationModel
    {
        
    }

    public class DrainFillReportsResult : DrainFill
    {
        public string UserName { get; set; }
        public int Customer_Id { get; set; }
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
        public string Customer_Name { get; set; }
        public decimal? RentalDays { get; set; }
        public decimal? Total { get; set; }

    }
    public class CustomerCallHistoryReportResult : CustomerCallHistory
    {
        public string Customer_Name { get; set; }
        public string Lead_Name { get; set; }
        public string User_Name { get; set; }
        public string Lead_Status_Before_Name { get; set; }
        public string Lead_Status_After_Name { get; set; }
        public DateTime? LastMailSentAt { get; set; }

    }

    public class OrderOverviewSaleReportResult
    {
        public int SaleAccountId { get; set; }
        public decimal? TotalSum { get; set; }
        public string SaleAccountName { get; set; }
        public string SaleAccountNumber { get; set; }

    }
}
