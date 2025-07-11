using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{

    public class ProformaInvoiceWithPackingHistoryViewModel
    {
        public int OrderOverviewId { get; set; }
        public string Number { get; set; }
        public string Description { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalPackedQty { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal? NetPrice { get; set; }
        public decimal? BasePrice { get; set; }
        public string UnitName { get; set; }
        public int? OrderIndex { get; set; }
        // Packing history - empty if fully packed in single entry
        public List<PackingBatchGroup> PackingBatches { get; set; } = new List<PackingBatchGroup>();
    }

    public class PackingBatchGroup
    {
        public int PackingListId { get; set; }
        public string PackingListNumber { get; set; }
        public DateTime PackedDate { get; set; }
        public string PackedByName { get; set; }
        public decimal PackedQty { get; set; }
        public bool IsSelectedForInvoice { get; set; } = false;
        public string PackingReference { get; set; }
        public int OrderOverviewId { get; set; }
        public int PackingListItemId { get; set; }
    }

    public class SelectedPackingBatch
    {
        public int PackingListId { get; set; }
        public int PackingListItemId { get; set; } // Direct reference
        public int OrderOverviewId { get; set; } // OrderOverview reference
        public decimal Qty { get; set; }
        public DateTime PackedDate { get; set; }
        public string BatchReference { get; set; }
    }
    public class ProformaInvoiceResult
    {
        public int OrderId { get; set; }
        public List<ProformaInvoiceLine> InvoiceLines { get; set; } = new List<ProformaInvoiceLine>();
        public decimal TotalAmount { get; set; }
        public DateTime GeneratedDate { get; set; }
        public string SelectionSummary { get; set; }
    }

    public class ProformaInvoiceLine
    {
        public int OrderOverviewId { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string PackingReference { get; set; }
        public DateTime PackedDate { get; set; }
        public int PackingListItemId { get; set; } // Direct reference to PackingListItem
    }
}