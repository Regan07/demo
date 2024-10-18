using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderOverviewWrapper
    {
    }

    public class OrderOverviewGetViewFilter
    {
        public int InvoicedFilter { get; set; }//1 = invoiced , 2 = not invoiced
        public int ProductHourFilter { get; set; }// 1- only products, 2 - only hours
        public int ExcludedFromInvoiceFilter { get; set; } // 1 - excluded only, 2 - not excluded only
        public DateTime? InvoiceDate_From { get; set; }
        public DateTime? InvoiceDate_Till { get; set; }
        public DateTime? HourFilledDate_From { get; set; }
        public DateTime? HourFilledDate_Till { get; set; }
        public List<int> ProductGroups { get; set; }
        public List<string> EnabledColumns { get; set; }
        public List<string> ZonesFilter { get; set; }

        public DateTime? CreatedDate_From { get; set; }
        public DateTime? CreatedDate_Till { get; set; }
    }

    public class OrderOverviewPackageContent
    {
        public decimal? Qty { get; set; }
        public string UnitName { get; set; }
        public string Description { get; set; }
    }
}
