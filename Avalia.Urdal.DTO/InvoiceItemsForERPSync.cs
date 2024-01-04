using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class InvoiceItemsForERPSync
    {
        public int Id { get; set; }
        public decimal? Qty { get; set; }
        public decimal? Base_Price { get; set; }
        public decimal? Net_Price { get; set; }
        public decimal? Price { get; set; }
        public int? SaleAccountId { get; set; }
        public string Description { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Vat { get; set; }
        public int? VatCode { get; set; }
        public int? Product_Id { get; set; }
        public int? SaleAccountNumber { get; set; }
    }
}
