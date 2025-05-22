using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class ResultBase
    {
        public bool status { get; set; }
        public int errorCode { get; set; }
        public string errorMessage { get; set; }
    }
}
