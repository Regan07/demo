using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ShareAttachment
    {
        public string Subject { get; set; }
        public List<string> To { get; set; }
        public List<string> Cc { get; set; }
        public List<string> Bcc { get; set; }
        public string FileName { get; set; }
        public string VisibleFileName { get; set; }
        public string Body { get; set; }

        public string FromMailAddress { get; set; }
    }

    public class OrderPriceRequestShare : ShareAttachment
    {
        public string HtmlContent { get; set; }
        public int SupplierId { get; set; }
        public List<int> SupplierContactIds { get; set; }
        public List<int> SelectedOrderLineIds { get; set; }
        public List<string> SelectedDocumentIds { get; set; }
    }

}
