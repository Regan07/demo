using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductionOrderItemHistorySimplifiedModel : DTO_IdEntity
    {
        public virtual int ProductionOrderItem_Id { get; set; }
    }

    public class DTO_ProductionOrderItemHistorySimplifiedModelWithUserIdAndDate : DTO_ProductionOrderItemHistorySimplifiedModel
    {
        public virtual int? User_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }
    }
}
