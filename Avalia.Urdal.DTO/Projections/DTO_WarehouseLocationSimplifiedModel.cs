using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseLocationSimplifiedModel : DTO_IdEntity
    {
        public virtual string Name { get; set; }
    }

    public class DTO_WarehouseLocationSimplifiedModelWithWarehouseId : DTO_WarehouseLocationSimplifiedModel
    {
        public virtual int WarehouseId { get; set; }
    }
}
