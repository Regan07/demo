using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO.Charts
{
    public class OrdersCost_Vs_Earning_Chart
    {
        public decimal Cost { get; set; }
        public decimal Earning { get; set; }
        public int InvoiceMonth { get; set; }
        public int RecordType { get; set; }
    }
    public class OrdersCost_Vs_Earning_Chart_xData
    {
        public string name { get; set; }
       // public string color { get; set; }
        public List<Decimal> data { get; set; }
    }
    public class OrdersCost_Vs_Earning_ChartJsonData
    {
        public List<OrdersCost_Vs_Earning_Chart_xData> series { get; set; }
        public List<string> categories { get; set; }
        public decimal sum_cost { get; set; }
        public decimal sum_earning { get; set; }
    }
}
