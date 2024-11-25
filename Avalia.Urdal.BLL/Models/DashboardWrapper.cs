using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class DashboardWrapper
    {
        public List<DashboardChartResult> TurnOverThisMonth { get; set; }
    }

    public class DashboardChartResult
    {
        public string Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Value { get; set; }
        public int Order { get; set; }
    }

    public class DashboardOrderFilter
    {
        public int View { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class RentalPercentage
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Available { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal RentedOut { get; set; }
    }

    public class DashboardWidetResult
    {
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalHours { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalAbsenceHours { get; set; }
        public int TotalUnAssignedOrders { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ThisMonthSale { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ThisYearSale { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalOfferValue { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal TotalAcceptedOfferValue { get; set; }
    }

    public class OrderDashboardResult
    {
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public int? OrderNumber { get; set; }
        public OrderDashboardHoursResult HoursData { get; set; }
    }

    public class OrderDashboardWidgetChartResult
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Hours_To_Approve { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Hours_To_Invoice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Orderlines_To_Invoice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Orderlines_Invoiced { get; set; }
        public List<DashboardChartResult> Sales_Report { get; set; }
    }


    public class OrderDashboardRequest
    {
        public int OrderId { get; set; }
        public int ProjectId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> Users { get; set; }
        public int Year { get; set; }
    }

    public class OrderDashboardHoursResult
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Hours { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Break_Hours { get; set; }
        public List<OrderDashboardHourAdditionsResult> HourAdditionsResult { get; set; }
    }
    public class OrderDashboardHourAdditionsResult
    {
        public int Addition_Id { get; set; }
        public string Addition_Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Addition_Hours { get; set; }

    }
    public class PcKasseFilterModel
    {
        public DateTime? Sale_Start_Date { get; set; }
        public DateTime? Sale_End_Date { get; set; }
        public DateTime? Sale_By_Group_Startdate { get; set; }
        public DateTime? Sale_By_Group_Enddate { get; set; }
        public DateTime? Sale_By_Product_Startdate { get; set; }
        public DateTime? Sale_By_Product_Enddate { get; set; }
    }

    public class NosoDashboardWrapper
    {
        public List<NosoDashboardChartResult> TopCustomers { get; set; }
        public NosoDashboardChartResult TurnOverThisMonth { get; set; }
        public List<NosoDashboardOrderStoreResult> Orders { get; set; }
    }

    public class NosoDashboardChartResult
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    public class NosoDashboardOrderStoreResult
    {
        public string Name { get; set; }
        public decimal Store { get; set; }
        public decimal Web { get; set; }
    }

}
