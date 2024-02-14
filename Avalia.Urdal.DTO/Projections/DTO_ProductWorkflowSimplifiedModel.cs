using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductWorkflowSimplifiedModel : DTO_IdEntity
    {
        public virtual string Name { get; set; }
        public virtual bool? Is_Generate_WIN { get; set; }
    }
}
