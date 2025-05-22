using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_CustomerSimplifiedModel : DTO_Identity
    {
        public virtual string Name { get; set; }
        public virtual string Email { get; set; }
    }
    public class DTO_CustomerModelWithPhone : DTO_CustomerSimplifiedModel
    {
        public virtual string Phone { get; set; }
        public virtual string Phone_Dialcode { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithTripletexInfo : DTO_CustomerSimplifiedModel
    {
        public virtual string Tripletex_Id { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithVismaBusniess : DTO_CustomerModelWithPhone
    {
        public virtual string VismaBusiness_Id { get; set; }
        public virtual int? VismaBusiness_Associate_Id { get; set; }
    }
}
