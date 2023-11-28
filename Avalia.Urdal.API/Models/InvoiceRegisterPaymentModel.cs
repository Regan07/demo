using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class InvoiceRegisterPaymentModel
    {
        public List<int> Ids { get; set; }
        public DateTime? PaidOn { get; set; }
        public string Type { get; set; }

    }
}
