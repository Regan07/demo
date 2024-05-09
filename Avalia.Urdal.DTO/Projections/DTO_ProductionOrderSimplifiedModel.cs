using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductionOrderSimplifiedModel : DTO_IdEntity
    {
        public virtual string Number { get; set; }
        public virtual DateTime? Order_Date { get; set; }
        public virtual string Status { get; set; }
        public virtual int? SaleOrderId { get; set; }
    }

    public class DTO_ProductionOrderSimplifiedModelWithResponsibleAndParticipant : DTO_ProductionOrderSimplifiedModel
    {
        public virtual int? ResponsibleId { get; set; }
        public virtual string Participants { get; set; }
    }
}
