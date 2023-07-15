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
    }
}
