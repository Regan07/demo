using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderDetailViewModel : Order
    {
        public string CustomerName { get; set; }
        public string ContactName { get; set; }
        public string DeliveryAddressValue { get; set; }
        public string InvoiceToName { get; set; }
        public string CategoryName { get; set; }
        public string TypeName { get; set; }
        public string StatusName { get; set; }
        public string StandardName { get; set; }
        public string ChecklistDefaultName { get; set; }
        public string MainOrderNumber { get; set; }
        public string MainOrderName { get; set; }

        public string ProjectNumber { get; set; }
        public string ProjectName { get; set; }
    }
}
