using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_LeadContactSimplifiedModel : DTO_IdEntity
    {
        public virtual int LeadId { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
    }

    public class DTO_LeadContactSimplifiedModelWithMainContact : DTO_LeadContactSimplifiedModel
    {
        public virtual bool IsMain { get; set; }
        public virtual string MobilePhone { get; set; }
        public virtual string Email { get; set; }
    }
}
