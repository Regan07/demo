using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_LeadSimplifiedModel : DTO_IdEntity
    {
        public virtual string Name { get; set; }
    }
    public class DTO_LeadSimplifiedModelWithPhone : DTO_CustomerSimplifiedModel
    {
        public virtual string Phone { get; set; }
        public virtual string Phone_Dialcode { get; set; }
    }
}
