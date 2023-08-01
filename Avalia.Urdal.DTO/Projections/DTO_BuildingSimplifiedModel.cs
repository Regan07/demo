using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_BuildingSimplifiedModel : DTO_IdEntity
    {
        public virtual string Address { get; set; }
        public virtual string Short_Name { get; set; }
    }
}
