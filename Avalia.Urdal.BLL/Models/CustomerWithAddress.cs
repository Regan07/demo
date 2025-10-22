using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class CustomerWithAddress
    {
        public Customer Customer { get; set; }
        public List<CustomerAddress> CustomerAddresses { get; set; }
    }

    public class CustomerViewModel : Customer
    {
        public bool HaveActiveEquipments { get; set; }
    }

    public class CustomerExistsModel
    {
        public string OrganizationNumber { get; set; }
        public string Name { get; set; }
    }

    public class CustomerWithUniMicroAddresID : Customer
    {
        public int UniMicroAddresID { get; set; }
    }

    public class ProdcutHourDiscountEarningCommonModel : DiscountGroup
    {
        public int Worktype_Id { get; set; }
    }

    public class GlobalPhoneNumberModel
    {
        public string DialCode { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class GlobalNameAndEmailModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool? IsMain { get; set; }
    }

    public class CustomerPhoneNumber : GlobalPhoneNumberModel
    {
        public string Name { get; set; }
        public bool IsCustomer { get; set; }
        public bool IsLead { get; set; }

    }

    public class LeadPhoneNumber
    {
        public string DialCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Name { get; set; }
        public bool IsLead { get; set; }
    }

    public class OrderHistoryWrapper
    {
        public int Id { get; set; }
        public bool IsDBAudit { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }


        // Customer History
        public string Comments { get; set; }
        public string Type { get; set; }
        public string MailSentId { get; set; }
        public string MailId { get; set; }
        public int? NoteId { get; set; }
        public int? Status { get; set; }
        //
        public string StatusName { get; set; }
        public string UpdatedByCustomerName { get; set; }

        // List of related DB audit logs for grouped changes
        public List<DBAuditLog> DBAuditLogs { get; set; }
    }

    public class CustomerHistoryWrapper
    {
        public int Id { get; set; }
        public bool IsDBAudit { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }

        // Customer History
        public string Comments { get; set; }
        public string Type { get; set; }
        public int? MailSentId { get; set; }
        public int? NoteId { get; set; }

        // List of related DB audit logs for grouped changes
        public List<DBAuditLog> DBAuditLogs { get; set; }
    }

    public class ProductHistoryResponse
    {
        public string RecordType { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string WayOfUpdate { get; set; }

        // DetailHistory
        public virtual string DetailHistory_Comments { get; set; }
        public virtual string DetailHistory_Type { get; set; }

        // ProductPriceHistory
        public virtual DateTime? PriceHistory_PriceValidFrom { get; set; }
        public virtual decimal? PriceHistory_RealCostNOK { get; set; }
        public virtual decimal? PriceHistory_SalePrice { get; set; }
        public virtual decimal? PriceHistory_SupplierPrice { get; set; }
        public virtual int PriceHistory_SupplierId { get; set; }
        public string PriceHistory_SupplierName { get; set; }
    }

    public class AddHistoryForCustomer
    {
        public int CustomerId { get; set; }
        public string Type { get; set; }
        public string Comments { get; set; }
        public string Content { get; set; }
        public int? MailSentId { get; set; }
    }

    public class CustomerSearch
    {
        public int UserId { get; set; } // if user id sets then get only that user assigned customers
        public string SearchTerm { get; set; }
    }

    public class BulkAddHistoryForLeadOrCustomer
    {
        public Dictionary<int, int> RecordData { get; set; }
        public string Type { get; set; }
        public string Comments { get; set; }
        public string Content { get; set; }
    }

    public class CustomerAddressZip
    {
        public int? From { get; set; }
        public int? To { get; set; }
    }
}
