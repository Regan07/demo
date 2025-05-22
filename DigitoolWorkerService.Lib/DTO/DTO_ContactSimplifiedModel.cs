using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_ContactSimplifiedModel : DTO_Identity
    {
        public virtual int Customer_Id { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
    }

    public class DTO_ContactSimplifiedModelWithVismaBusniess : DTO_ContactSimplifiedModel
    {
        public virtual string VismaBusiness_Id { get; set; }
    }
}
