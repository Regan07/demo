using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class DashboardWrapper
    {
        public List<DashboardChartResult> TurnOverThisMonth { get; set; }
    }

    public class DashboardChartResult
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
        public int Order { get; set; }
    }

    public class DashboardOrderFilter
    {
        public int View { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class DashboardWidetResult
    {
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public double TotalHours { get; set; }
        public double TotalAbsenceHours { get; set; }
        public int TotalUnAssignedOrders { get; set; }
        public decimal ThisMonthSale { get; set; }
        public decimal ThisYearSale { get; set; }
        public decimal TotalOfferValue { get; set; }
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
        public float Hours_To_Approve { get; set; }
        public float Hours_To_Invoice { get; set; }
        public decimal Orderlines_To_Invoice { get; set; }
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
        public float Total_Hours { get; set; }
        public float Total_Break_Hours { get; set; }
        public List<OrderDashboardHourAdditionsResult> HourAdditionsResult { get; set; }
    }
    public class OrderDashboardHourAdditionsResult
    {
        public int Addition_Id { get; set; }
        public string Addition_Name { get; set; }
        public float Addition_Hours { get; set; }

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

}
