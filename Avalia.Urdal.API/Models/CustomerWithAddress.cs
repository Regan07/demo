using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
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
        public decimal? Discount { get; set; }
        public decimal? Earning_Percentage { get; set; }
    }
}
