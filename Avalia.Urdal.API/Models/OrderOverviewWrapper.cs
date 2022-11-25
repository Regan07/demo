using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderOverviewWrapper
    {
    }

    public class OrderOverviewGetViewFilter
    {
        public int InvoicedFilter { get; set; }
        public bool? OnlyHours { get; set; }
        public bool? OnlyProducts { get; set; }
        public List<int> ProductGroups { get; set; }
    }
}
