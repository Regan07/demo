using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_OrderEquipmentSimplifiedModel : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int Equipment_Id { get; set; }
    }
}
