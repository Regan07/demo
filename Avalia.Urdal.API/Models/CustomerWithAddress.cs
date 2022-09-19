using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class CustomerWithAddress
    {
        public Customer Customer { get; set; }
        public List<CustomerAddress> CustomerAddresses { get; set; }
    }

    public class CustomerWithUniMicroAddresID : Customer
    {
        public int UniMicroAddresID { get; set; }
    }
}
