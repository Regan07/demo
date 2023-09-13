using Microsoft.Graph;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class DigicareWrapper
    {
    }

    public class DigicareAuthResponse
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
    }

    public class DigicareReceiptsResponse
    {
        public string id { get; set; }
        public string filename { get; set; }
        public string deliveryStatus { get; set; }
        public DateTime? date { get; set; }
    }

    public class DigicareReceiptWithTenantInfo : DigicareReceiptsResponse
    {
        public string OrganizationNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? EHFSentOn { get; set; }
    }

    public class DigicareReceiptsByTenant 
    {
        public string TenantName { get; set; }
        public List<DigicareReceiptWithTenantInfo> Receipts { get; set; }
    }
}
