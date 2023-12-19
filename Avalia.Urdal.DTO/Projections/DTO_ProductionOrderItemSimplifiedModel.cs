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
}
