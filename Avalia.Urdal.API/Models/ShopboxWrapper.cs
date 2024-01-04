using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class ShopboxWrapper
    {
        public class ShopboxAuthTokenResult
        {
            public string accessToken { get; set; }
        }

        public class ShopboxCredential
        {
            public string username { get; set; }
            public string key { get; set; }
        }

        public class ShopboxApiResult<T>
        {
            public List<T> data { get; set; }
        }

        public class ShopboxClient
        {
            public int uid { get; set; }
            public int client { get; set; }
        }

        public class ShopboxCustomer
        {
            public int uid { get; set; }
            public string name { get; set; }
            public string mail { get; set; }
            public string phone { get; set; }
            public int? prefix_country_id { get; set; }
            public int client { get; set; }
            public int? address { get; set; }
            public string address_text { get; set; }
            public string vat_no { get; set; }
            public string discount_group { get; set; }
            public int? account_type { get; set; }
            public int? type { get; set; }
            public string custom_number { get; set; }
            public string comment { get; set; }
            public string customer_number { get; set; }
        }

        public class ShopboxCustomerCreateUpdateModel : ShopboxCustomer
        {
            public ShopboxAddress address { get; set; }
        }

        public class ShopboxCustomerViewModel : ShopboxCustomer
        {
            public ShopboxAddress address0 { get; set; }
        }

        public class ShopboxAddress
        {
            public string city_name { get; set; }
            public int country = 158;
            public string street_name { get; set; }
            public string zip_code { get; set; }
        }

        public class ShopboxProduct
        {
            public int uid { get; set; }
            public string name { get; set; }
            public int tag { get; set; }
            public string official_name { get; set; }
            public string kitchen_name { get; set; }
            public bool? is_favourite { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal stock_price { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal selling_price { get; set; }
            public string code { get; set; }
            public string sku_code { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? quantity { get; set; }
            public int client { get; set; }
            public string color { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? weight { get; set; }
            public string description { get; set; }
            public int tax { get; set; }
            public int? unit { get; set; }
            public int tax_in_stay { get; set; }
            public int is_visible { get; set; }
            public ShopboxProductTax tax0 { get; set; }
            public ShopboxUnit unit0 { get; set; }
            public Int32 tstamp { get; set; }
        }

        public class ShopboxBasketModel
        {
            public int uid { get; set; }
            public int type { get; set; }
            public string type_text { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal total_amount { get; set; }
            public int client { get; set; }

            [JsonConverter(typeof(NumericConverter<float>))]
            public float? discount { get; set; }
            public string customer { get; set; }
            public int? order_id { get; set; }
            public int creation_time { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total_no_discount { get; set; }
            public ShopboxAccountModel account0 { get; set; }
            public List<ShopboxBasketItemModel> basket_items { get; set; }
        }

        public class ShopboxAccountModel
        {
            public int uid { get; set; }
            public string username { get; set; }
            public string first_name { get; set; }
            public string middle_name { get; set; }
            public string last_name { get; set; }
            public string title { get; set; }
            public string mobile { get; set; }
        }

        public class ShopboxBasketItemModel
        {
            public int uid { get; set; }
            public string quantity { get; set; }
            public int? product { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? discount { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? custom_price { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total_no_tax { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? tax { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? vat_percentage { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total_no_discount { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? selling_price { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? selling_price_no_discount { get; set; }
        }

        public class ShopboxProductTax
        {
            public int uid { get; set; }
            public string name { get; set; }
            public int enabled { get; set; }
            
            [JsonConverter(typeof(NumericConverter<float>))]
            public float percentage { get; set; }
            public int client { get; set; }

        }

        public class ShopboxProductCategory
        {
            public int uid { get; set; }
            public string name { get; set; }
            public int client { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? weight { get; set; }
            public string image { get; set; }
            public string color { get; set; }
            public int product_count { get; set; }
            public int is_visible { get; set; }

        }

        public class ShopboxProductStock
        {
            public int branch { get; set; }
            public int product { get; set; }
            //public int? product_variance { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? quantity { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? add_quantity { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? min_quantity { get; set; }

            /*additional*/
            public int uid { get; set; }
            public string note { get; set; }
        }

        public class ShopboxUnit
        {
            public int uid { get; set; }
            public string name { get; set; }
        }

        public class ShopboxException
        {
            public ShopboxExceptionMessage error { get; set; }
        }

        public class ShopboxExceptionMessage
        {
            public string message { get; set; }
        }

        public class ShopboxExceptionErrorArray
        {
            public List<string> error { get; set; }
        }

        public class ShopboxTransactionCustomerView
        {
            public string Customer_Id { get; set; }
            public string Customer_Name { get; set; }
            public int Total_Transactions { get; set; }
            public int Total_Invoiced { get; set; }
            public int Total_Yet_To_Invoice { get; set; }
            public int Total_Cancelled { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? Total_Amount { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? Total_Cancelled_Amount { get; set; }
            
            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? Total_Invoiced_Amount { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? Total_Yet_To_Invoice_Amount { get; set; }
        }
    }
}
