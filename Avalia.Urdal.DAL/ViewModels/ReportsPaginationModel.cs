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
}
