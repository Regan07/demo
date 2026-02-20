using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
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
        public string Locale { get; set; }
        public bool isAttachmentFromChecklistApi { get; set; }
        public bool? Send_Invoice_Link_With_Tracking { get; set; }
        //
        public int? ModuleId { get; set; }
        public int? Type { get; set; }
        public int? RecordId { get; set; }
        public bool? CompressToZip { get; set; }

        // HTml model
        public string Content { get; set; }
        public int? ReportType { get; set; } // service, orderconfirmation
        public bool? SeparatePdfPerEquipment { get; set; }
    }

    public class OrderPriceRequestShare : ShareAttachment
    {
        public string HtmlContent { get; set; }
        public int SupplierId { get; set; }
        public List<int> SupplierContactIds { get; set; }
        public List<int> SelectedOrderLineIds { get; set; }
        public List<string> SelectedDocumentIds { get; set; }
    }

    public class ShareAttachmentWithRecepientsRemember : ShareAttachment
    {
        public bool? RememberRecepients { get; set; }
        public string DefaultMailTemplateAction { get; set; }
    }
    public class ShareInspectionChecklistAttachment : ShareAttachment
    {
        public List<int> Inspection_Ids { get; set; }
    }

    public class ShareCertificate : ShareAttachment
    {
        public bool Include_Documents { get; set; }

        public bool Share_To_Defined_Customers { get; set; }
    }
}
