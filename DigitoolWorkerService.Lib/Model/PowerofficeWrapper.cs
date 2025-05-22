using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class PowerofficeWrapper
    {
    }

    public class PowerofficeIncomingInvoice
    {
        public PowerofficeStandardBusinessDocument StandardBusinessDocument { get; set; }
    }
    public class PowerofficeStandardBusinessDocument
    {
        public PowerofficeInvoice Invoice { get; set; }
    }

    public class PowerofficeInvoice
    {
        public int ID { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }
        public string Note { get; set; }
    }

    public class PowerofficeInvoiceLine
    {
        public int ID { get; set; }
        public int InvoicedQuantity { get; set; }
        public int LineExtensionAmount { get; set; }
        public PowerofficeInvoiceLineItem Item { get; set; }
    }

    public class PowerofficeInvoiceLineItem
    {
        public string Name { get; set; }

    }

    public class PowerofficeInvoiceLinePrice
    {
        public float PriceAmount { get; set; }
        public int BaseQuantity { get; set; }

    }
}
