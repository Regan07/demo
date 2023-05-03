using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderOverviewWrapper
    {
    }

    public class OrderOverviewGetViewFilter
    {
        public int InvoicedFilter { get; set; }//1 = invoiced , 2 = not invoiced
        public int ProductHourFilter { get; set; }// 1- only products, 2 - only hours
        public List<int> ProductGroups { get; set; }
        public List<string> EnabledColumns { get; set; }
    }
}
