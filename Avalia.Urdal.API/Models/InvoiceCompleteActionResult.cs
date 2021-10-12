using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class InvoiceCompleteActionResult
    {
        public int InvoiceId { get; set; }
        public int Status { get; set; }
        public string ErrorMessage { get; set; }
    }
}
