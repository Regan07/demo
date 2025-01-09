
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class BulkSave
    {
        public List<int> Ids { get; set; }
    }

    public class WarehouseOrderItemBulkSave
    {
        public List<WarehouseOrderItemSaveModel> Items { get; set; }
    }

    public class InvoiceItemBulkSave
    {
        public List<InvoiceItem> Items { get; set; }
        public bool DoStockReverse { get; set; }
    }

    public class BulkSaveInvoiceChecklist
    {
        public List<InvoiceChecklist> Items { get; set; }
    }

    public class CustomerNetPriceBulkSave
    {
        public List<CustomerNetPrice> Items { get; set; }
    }
}
