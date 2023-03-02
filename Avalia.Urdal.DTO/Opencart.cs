using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class Opencart
    {
    }

    public class OpencartSaleOrderItemViewModel
    {
        public string _id { get; set; }
        public string SaleOrderId { get; set; }
        public int order_product_id { get; set; }
        public int product_id { get; set; }
        public int quantity { get; set; }
        public string price_formated { get; set; }
        public double price { get; set; }
        public double price_exclude_tax { get; set; }
        public string total_formated { get; set; }
        public double total { get; set; }
        public double total_exclude_tax { get; set; }
        public double total_tax { get; set; }

        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
    }

    public class OpencartOrderPaginationRequest : PaginationRequestIntegration
    {
        public string CustomerId { get; set; }
    }
    public class OpencartSaleOrderPaginationModel
    {
        public int Id { get; set; }
        public int order_id { get; set; }
        public int invoice_no { get; set; }
        public string invoice_prefix { get; set; }
        public int store_id { get; set; }
        public string store_name { get; set; }
        public string store_url { get; set; }
        public int customer_id { get; set; }
        public string payment_method { get; set; }
        public string comment { get; set; }
        public string tracking { get; set; }
        public int currency_id { get; set; }
        public string currency_code { get; set; }
        public DateTime date_added { get; set; }
        public DateTime date_modified { get; set; }
        public double shipping_total { get; set; }
        public double item_total_tax { get; set; }
        public double item_total_exclude_tax { get; set; }
        public double subtotal { get; set; }
        public double total { get; set; }
        public string CustomerName { get; set; }
        public int TotalResult { get; set; }
    }
}
