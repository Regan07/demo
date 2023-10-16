using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ContactSimplifiedModel : DTO_IdEntity
    {
        public virtual int Customer_Id { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
    }

    public class DTO_ContactSimplifiedModelWithTripletexIdOnly : DTO_IdEntity
    {
        public virtual string Tripletex_Id { get; set; }
    }

    public class DTO_ContactSimplifiedModelWithVismaBusniess : DTO_ContactSimplifiedModel
    {
        public virtual string VismaBusiness_Id { get; set; }
    }
}
