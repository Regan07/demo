using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_StockSnapshot : DTO_Identity
    {
        public virtual DateTime Date { get; set; }
    }
}
