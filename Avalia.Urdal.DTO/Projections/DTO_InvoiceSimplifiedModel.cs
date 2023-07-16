using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_InvoiceSimplifiedModel : DTO_IdEntity
    {

    }

    public class DTO_InvoiceSimplifiedModelWithOnlyGrandTotal : DTO_IdEntity
    {
        public virtual decimal? Grand_Total { get; set; }
    }
}
