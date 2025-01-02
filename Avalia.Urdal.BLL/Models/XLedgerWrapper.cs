using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class XLedgerWrapper
    {
    }

    public class XLedgerCsvModel
    {
        public string id { get; set; }
        public int VoucherNo { get; set; }//nnn
        public string VoucherDate { get; set; }//yyyymmdd
        public string VoucherType { get; set; }
        public string Period { get; set; }//nn
        public string FiscalYear { get; set; }//yyy
        public string Account { get; set; }
        public string TaxRule { get; set; }
        public string Amount { get; set; }//nnnn.nn
        public string CustomerNo { get; set; }
        public string Dummy1 { get; set; }
        public string CustomerName { get; set; }
        public string StreetAddress { get; set; }
        public string ZipCode { get; set; }
        public string Place { get; set; }
        public string InvoiceNo { get; set; }
        public string XIdentifier { get; set; }//Kid
        public string DueDate { get; set; }//yyyymmdd
        public string Dummy2 { get; set; }
        public string BankAccount { get; set; }
        public string Text { get; set; }
        public string Text2 { get; set; }
        public string Dummy3 { get; set; }
        public string Posting1 { get; set; }
        public string Posting2 { get; set; }
        public string PaymentTerms { get; set; }
        public string AmountFlag { get; set; }
        public decimal GrossAmount { get; set; }//nnnn.nn
        public string EOL { get; set; }
    }

    public class XledgerGL2CSVModel
    {
        public string Field_1 { get; set; }
        public string Field_2 { get; set; }
        public string Field_3 { get; set; }
        public string Field_4 { get; set; }
        public string Field_5 { get; set; }
        public string Field_6 { get; set; }
        public string Field_7 { get; set; }
        public string Field_8 { get; set; }
        public string Field_9 { get; set; }
        public string Field_10 { get; set; }
        public string Field_11 { get; set; }
        public string Field_12 { get; set; }
        public string Field_13 { get; set; }
        public string Field_14 { get; set; }
        public string Field_15 { get; set; }
        public string Field_16 { get; set; }
        public string Field_17 { get; set; }
        public string Field_18 { get; set; }
        public string Field_19 { get; set; }
        public string Field_20 { get; set; }
        public string Field_21 { get; set; }
        public string Field_22 { get; set; }
        public string Field_23 { get; set; }
        public string Field_24 { get; set; }
        public string Field_25 { get; set; }
        public string Field_26 { get; set; }
        public string Field_27 { get; set; }
        public string Field_28 { get; set; }
        public string Field_29 { get; set; }
        public string Field_30 { get; set; }
        public string Field_31 { get; set; }
        public string Field_32 { get; set; }
        public string Field_33 { get; set; }
        public string Field_34 { get; set; }
        public string Field_35 { get; set; }
        public string Field_36 { get; set; }
        public string Field_37 { get; set; }
        public string Field_38 { get; set; }
        public string Field_39 { get; set; }
        public string Field_40 { get; set; }
        public string Field_41 { get; set; }
        public string Field_42 { get; set; }
        public string Field_43 { get; set; }
        public string Field_44 { get; set; }
        public string Field_45 { get; set; }
        public string Field_46 { get; set; }
        public string Field_47 { get; set; }
        public string Field_48 { get; set; }
        public string Field_49 { get; set; }

    }

    public class xLedgerShareModel
    {
        public List<int> InvoiceIds { get; set; }
        public List<string> To { get; set; }
        public int Type { get; set; }
    }
}
