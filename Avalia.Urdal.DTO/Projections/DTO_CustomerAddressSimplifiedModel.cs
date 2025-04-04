using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_CustomerAddressSimplifiedModel : DTO_IdEntity
    {
        public virtual int Customer_Id { get; set; }
    }

    public class DTO_CustomerAddressSimplifiedModelWithShopify : DTO_CustomerAddressSimplifiedModel
    {
        public virtual long? ShopifyId { get; set; }
    }
}
