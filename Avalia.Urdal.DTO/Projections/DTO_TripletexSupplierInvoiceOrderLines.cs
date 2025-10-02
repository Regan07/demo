using System.Collections.Generic;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_TripletexSupplierInvoiceOrderLines : DTO_IdEntity
    {
        public virtual string OrderLines { get; set; }
        public virtual string RelatedOrders { get; set; }
    }
}