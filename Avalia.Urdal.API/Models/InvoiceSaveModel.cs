using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class InvoiceSaveModel
    {
        public Invoice Invoice { get; set; }
        public List<InvoiceItemSaveModel> InvoiceItems { get; set; }
    }

    public class InvoiceItemSaveModel
    {
        public InvoiceItem Item { get; set; }
        public List<InvoiceItem> ChildItems { get; set; }
    }

    public class InvoiceItemDeleteModel
    {
        public List<int> ids { get; set; }
        public bool keep_for_further_invoicing { get; set; }
        public bool delete_only_parent_row { get; set; }
    }
    public class InvoicePreviewModal
    {
        public string Domain { get; set; }
        public string FileName { get; set; }
    }

    public class InvoiceAndInvoiceItems
    {
        public Invoice Invoice { get; set; }
        public IEnumerable<InvoiceItem> InvoiceItems { get; set; }
    }
}
