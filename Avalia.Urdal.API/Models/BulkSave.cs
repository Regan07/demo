
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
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
