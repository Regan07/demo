using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductionOrderItemSimplifiedModel : DTO_IdEntity
    {
        public int Order_Id { get; set; }
        public int Product_Id { get; set; }
    }

    public class DTO_ProductionOrderItemSimplifiedModelWithQtyAndInProdctionAndStatus : DTO_ProductionOrderItemSimplifiedModel
    {
        public virtual decimal? In_Production { get; set; }
        public virtual decimal? Produced { get; set; }
        public virtual int? Status { get; set; }
        public virtual int? ProductionItemId { get; set; }
        public virtual string Production_State { get; set; }
        public virtual DateTime? Date_On { get; set; }
        public virtual int? User_Id { get; set; }
    }
}
