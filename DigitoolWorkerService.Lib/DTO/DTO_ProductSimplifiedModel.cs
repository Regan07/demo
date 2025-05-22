using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_ProductSimplifiedModel : DTO_Identity
    {
        public virtual string Number { get; set; }
        public virtual string Name { get; set; }
    }

    public class DTO_ProductSimplifiedModelWithSalePrice : DTO_ProductSimplifiedModel
    {
        public virtual decimal? SalesPrice { get; set; }
    }
    public class DTO_ProductSimplifiedModelWithVismaBusniess : DTO_ProductSimplifiedModelWithSalePrice
    {
        public virtual string VismaBusiness_Id { get; set; }
    }

}
