using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseOrderSimplifiedModel : DTO_IdEntity
    {
        public virtual string Number { get; set; }
    }

    public class DTO_WarehouseOrderSimplifiedModelOnlyWithProductId : DTO_IdEntity
    {
        public virtual int ProductId { get; set; }
    }


    public class DTO_WarehouseOrderSimplifiedModelWithWarehouseId : DTO_WarehouseOrderSimplifiedModel
    {
        public virtual int WarehouseId { get; set; }
    }

    public class DTO_WarehouseOrderSimplifiedModelWithMinimalRequiredFields : DTO_WarehouseOrderSimplifiedModelWithWarehouseId
    {
        public virtual DateTime OrderDate { get; set; }
        public virtual int SupplierId { get; set; }
        public virtual DateTime? Estimated_Date { get; set; }
        public virtual string Type { get; set; }
    }
}
