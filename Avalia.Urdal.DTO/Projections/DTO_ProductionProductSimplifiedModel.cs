using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductionProductSimplifiedModel : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int Product_Id { get; set; }
        public virtual decimal? Quantity { get; set; }
        public virtual int? Workflow_Id { get; set; }
    }
}
