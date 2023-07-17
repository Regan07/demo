using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_OfferSimplifiedModel : DTO_IdEntity
    {
        public virtual int? Number { get; set; }
    }

    public class DTO_OfferSimplifiedModelWithName : DTO_OfferSimplifiedModel
    {
        public virtual string Name { get; set; }
    }

    public class DTO_OfferSimplifiedModelWithNameAndSharepointId : DTO_OfferSimplifiedModelWithName
    {
        public virtual string SharePoint_Id { get; set; }
    }

    public class DTO_OfferSimplifiedModelWithNameAndStatus : DTO_OfferSimplifiedModelWithName
    {
        public virtual int? Status { get; set; }
    }

    public class DTO_OfferSimplifiedModelWithNameAndStatusAndCustomerId : DTO_OfferSimplifiedModelWithNameAndStatus
    {
        public virtual int? Customer_Id { get; set; }
    }

    public class DTO_OfferSimplifiedModelWithProjectId : DTO_OfferSimplifiedModelWithName
    {
        public virtual int? Project_Id { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
    }
}
