using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class TwentyFourSevenWrapper
    {
    }

    public class TwentyFourSevenInvoiceSubmitModel
    {
        public List<TwentyFourSevenInvoice> Invoices { get; set; }
    }

    public class TwentyFourSevenInvoice
    {
        public TwentyFourSevenInvoiceModel Invoice { get; set; }
        public bool IsForeignCustomer { get; set; }
    }

    public class TwentyFourSevenInvoiceModel
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int? Number { get; set; }
        public int Type { get; set; }
        public int Customer_Id { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Completed_Date { get; set; }
        public decimal? Total_Sum { get; set; }
        public decimal? Rounding_Value { get; set; }
        public decimal? Grand_Total { get; set; }
        public string Comments { get; set; }
        public string External_Id { get; set; }
    }
}
