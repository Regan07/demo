using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProjectSimplifiedModel : DTO_IdEntity
    {
        public virtual int Number { get; set; }
    }

    public class DTO_ProjectSimplifiedModelWithName : DTO_ProjectSimplifiedModel
    {
        public virtual string Name { get; set; }
    }
}
