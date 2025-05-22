using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class OrderProductViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } // ProductName
        public string ProductDescription { get; set; } // ProductDescription
        public int Qty { get; set; }
    }
}
