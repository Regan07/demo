using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ChecklistSimplifiedModel : DTO_IdEntity
    {
        public virtual int Module { get; set; }
        public virtual string Name { get; set; }
    }

    public class DTO_ChecklistSimplifiedModelWithMachineChecklist : DTO_ChecklistSimplifiedModel
    {
        public virtual bool IsMachineServiceChecklist { get; set; }
    }
}
