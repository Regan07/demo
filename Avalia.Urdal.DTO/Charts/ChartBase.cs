using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO.Charts
{
    public class ChartBase
    {
        public string xData { get; set; }
        public string yData { get; set; }
    }
    public class Base_Chart_SeriesData
    {
        public string name { get; set; }
        public string color { get; set; }
        public List<Decimal> data { get; set; }
    }
    public class Base_ChartJsonData
    {
        public List<Base_Chart_SeriesData> series { get; set; }
        public List<string> categories { get; set; }
        public decimal sum_cost { get; set; }
        public decimal sum_earning { get; set; }
        public decimal total_sale_ex_vat { get; set; }
    }

    public class Base_DonutChart_SeriesData
    {
        public string name { get; set; }
        // public string color { get; set; }
        public Decimal data { get; set; }
    }
    public class Base_DonutChartJsonData
    {
        public List<Base_DonutChart_SeriesData> series { get; set; }
    }

    public class Budget_ChartJsonData
    {
        public List<Base_Chart_SeriesData> series { get; set; }
        public List<string> categories { get; set; }
        public decimal sum_budget { get; set; }
        public decimal sum_earning { get; set; }
    }
    public class UserFilter
    {
        public List<int> UserIds { get; set; }
    }

}
