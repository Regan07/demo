using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class MultipleIds
    {

    }

    public class MultipleIntIds
    {
        public List<int> ids { get; set; }
    }

    public class MultipleInvoiceableIntIds
    {
        public List<int> ids { get; set; }
        public List<int> approvalIds { get; set; }
        public DateTime? InvoiceDate { get; set; }
    }
}
