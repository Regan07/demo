using DigitoolService.Lib.DAL.AdminModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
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
    }

    public class DigicareReceiptWithTenantInfo : DigicareReceiptsResponse
    {
        public string OrganizationNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? EhfTime { get; set; }
    }
}
