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

    public class CustomerExistsModel
    {
        public string OrganizationNumber { get; set; }
        public string Name { get; set; }
    }

    public class CustomerWithUniMicroAddresID : Customer
    {
        public int UniMicroAddresID { get; set; }
    }

    public class ProdcutHourDiscountEarningCommonModel
    {
        public int Id { get; set; }
        public int Group_Id { get; set; }
        public int Worktype_Id { get; set; }
        public int CustomerPriority_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Discount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Earning_Percentage { get; set; }
    }

    public class CustomerHistoryWrapper : CustomerHistory
    {
        public string CreatedByName { get; set; }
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
}
