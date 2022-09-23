using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderWrapper
    {
    }

    public class OrdersTotal
    {
        public int CustomerOrderTotal { get; set; }
        public int SupplierOrderTotal { get; set; }
        public int TransferOrderTotal { get; set; }
        public int AdjustmentOrderTotal { get; set; }
        public int CCSheetTotal { get; set; }
        public int StoreSaleTotal { get; set; }
    }
}
