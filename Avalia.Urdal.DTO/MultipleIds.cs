using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class MultipleIds
    {
        public List<int> ids { get; set; }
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
