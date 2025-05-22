using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class HourSimplifiedModel : DTO_Identity
    {
        public virtual int? Order_Id { get; set; }
        public virtual DateTime? Start_Date { get; set; }
        public virtual DateTime? End_Date { get; set; }
        public virtual decimal? Amount { get; set; }
        public virtual decimal? To_Invoice { get; set; }
    }

}
