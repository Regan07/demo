using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class InvoiceHistoryViewWrapper
    {
        public InvoiceHistoryView Invoice { get; set; }
        public List<InvoiceItemHistoryView> Items { get; set; }
    }

    public class InvoiceHistoryView : InvoiceHistory
    {
        public string Customer_Name { get; set; }
        public string Our_Refrence_Name { get; set; }
    }

    public class InvoiceItemHistoryView : InvoiceItemHistory
    {
        public string Product_Number { get; set; }
        public string Product_Name { get; set; }
    }
}
