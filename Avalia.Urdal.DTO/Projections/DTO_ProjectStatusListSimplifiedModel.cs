using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProjectStatusListSimplifiedModel : DTO_IdEntity
    {
           public virtual string Name { get; set; }
           public virtual int Status { get; set; }
    }

}
