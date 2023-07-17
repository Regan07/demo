using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_HourSimplifiedModel : DTO_IdEntity
    {
        public virtual decimal? Amount { get; set; }
        public virtual decimal? To_Invoice { get; set; }
    }

    public class DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId : DTO_HourSimplifiedModel
    {
        public virtual int? Order_Id { get; set; }
        public virtual int? Work_Id { get; set; }
        public virtual int? User_Id { get; set; }
    }
}
