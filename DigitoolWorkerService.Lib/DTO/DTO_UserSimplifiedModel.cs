using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_UserSimplifiedModel : DTO_Identity
    {
        public virtual string Name { get; set; }
        public virtual string Email { get; set; }
        public virtual string Mobile { get; set; }
    }

    public class DTO_UserimplifiedModelWithVismaBusniess : DTO_UserSimplifiedModel
    {
        public virtual string VismaBusiness_Id { get; set; }
    }
}
