using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class OpencartWrapper
    {
        public class OpencartApiResult<T>
        {
            public int success { get; set; }
            public List<string> error { get; set; }
            public T data { get; set; }
        }

        public class OpencartRootObject
        {
            public int success { get; set; }
            public List<string> error { get; set; }
            public Dictionary<string, List<OpencartCategory>> data { get; set; }
        }
        
        public class OpencartApiResultAsList<T>
        {
            public List<T> data { get; set; }
        }
        public class ExtendedProperty
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public object Value { get; set; }
        }
        public class OpencartLanguage
        {
            public int language_id { get; set; }
            public string name { get; set; }
            public string code { get; set; }
            public string locale { get; set; }
            public string image { get; set; }
            public string directory { get; set; }
            public string sort_order { get; set; }
            public int status { get; set; }
        }

        public class OpencartCustomer
        {
            public int customer_id { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string telephone { get; set; }

            public List<OpencartAddress> addresses { get; set; }
        }

        public class OpencartCreateCustomer
        {
            public string firstname { get; set; }
            public string lastname { get; set; }
            public string email { get; set; }
            public string password { get; set; }
            public string confirm { get; set; }
            public string telephone { get; set; }
            public string fax { get; set; }
            public int newsletter { get; set; }
            public string status { get; set; }
            public string approved { get; set; }
            public int safe { get; set; }
            public int customer_group_id { get; set; }

            public List<OpencartAddress> address { get; set; }
        }

        public class OpencartCreateObjectResponse
        {
            public int id { get; set; }
        }

        public class OpencartAddress
        {
            public string firstname { get; set; }
            public string lastname { get; set; }
            public string company { get; set; }
            public string city { get; set; }
            public string address_1 { get; set; }
            public string country_id { get; set; }
            public string postcode { get; set; }
            public string zone_id { get; set; }
            public string address_2 { get; set; }
            public string address_id { get; set; }
            public int @default { get; set; }
            public Dictionary<string, string> custom_field { get; set; }
        }

        public class OpencartProduct
        {
            public int id { get; set; }
            public string manufacturer { get; set; }
            public string model { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal price { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal tax_value { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal rating { get; set; }
            public List<OpencartProductDescription> product_description { get; set; }
            public string manufacturer_id { get; set; }
            public int subtract { get; set; }
            public int tax_class_id { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? weight { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? length { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? width { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? height { get; set; }
            public List<List<OpencartCategory>> category { get; set; }
            public string sku { get; set; }
            public int minimum { get; set; }
            public int? quantity { get; set; }
            public int status { get; set; }
            public DateTime? date_added { get; set; }
            public DateTime? date_modified { get; set; }
        }

        public class OpencartProductDescription
        {
            public string name { get; set; }
            public string description { get; set; }
            public string meta_title { get; set; }
            public string meta_description { get; set; }
            public string meta_keyword { get; set; }
            public string tag { get; set; }
            public int? language_id { get; set; }
        }

        public class OpencartOrderModel
        {
            public int order_id { get; set; }
            public string invoice_no { get; set; }
            public string invoice_prefix { get; set; }
            public int? customer_id { get; set; }
            public string comment { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal total { get; set; }
            public string order_status { get; set; }
            public string currency_code { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? currency_value { get; set; }
            public DateTime date_added { get; set; }
            public DateTime date_modified { get; set; }

            public List<OpencartOrderProductModel> products { get; set; }
            public List<OpencartOrderHistoryModel> histories { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal shipping_exclude_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal shipping_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal shipping_total { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal item_total_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal item_total_exclude_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal subtotal { get; set; }
        }

        public class OpencartOrderProductModel
        {
            public int order_product_id { get; set; }
            public int product_id { get; set; }
            public string name { get; set; }
            public string model { get; set; }
            public int? quantity { get; set; }
            public string currency_code { get; set; }
            public string price_formated { get; set; }
            public string total_formated { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? currency_value { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? price { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? price_exclude_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total_exclude_tax { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal? total_tax { get; set; }
        }

        public class OpencartOrderHistoryModel
        {
            public string notify { get; set; }
            public string status { get; set; }
            public string comment { get; set; }
            public string date_added { get; set; }
        }

        public class OpencartOrderTotal
        {
            public string title { get; set; }
            public string text { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal value { get; set; }
        }

        public class OpencartCreateProduct
        {
            public string model { get; set; }
            public int quantity { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal price { get; set; }
            public int tax_class_id { get; set; }
            public string sku { get; set; }
            public int status { get; set; }
            public int shipping { get; set; }
            public int stock_status_id { get; set; }
            public string location { get; set; }
            public string date_available { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal weight { get; set; }
            public int weight_class_id { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal length { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal width { get; set; }

            [JsonConverter(typeof(NumericConverter<decimal>))]
            public decimal height { get; set; }
            public int length_class_id { get; set; }
            public int subtract { get; set; }
            public int minimum { get; set; }
            public string sort_order { get; set; }

            public List<int> product_store { get; set; }

            public List<OpencartProductDescription> product_description { get; set; }

            public List<int> product_category { get; set; }
            public int product_id { get; set; }

        }


        public class OpencartProductAttribute
        {
            public int attribute_id { get; set; }
            public List<OpencartProductAttributeDescription> product_attribute_description { get; set; }
        }

        public class OpencartProductAttributeDescription
        {
            public string text { get; set; }
            public int language_id { get; set; }
        }

        public class OpencartProductOption
        {
            public string type { get; set; }
            public int option_id { get; set; }
            public int required { get; set; }
            public List<OpencartProductOptionValue> product_option_value { get; set; }
        }
        public class OpencartProductOptionValue
        {
            public string price { get; set; }
            public string price_prefix { get; set; }
            public int subtract { get; set; }
            public int points { get; set; }
            public string points_prefix { get; set; }
            public int weight { get; set; }
            public string weight_prefix { get; set; }
            public int option_value_id { get; set; }
            public int quantity { get; set; }
        }

        public class OpencartManufacturer
        {
            public int manufacturer_id { get; set; }
            public string name { get; set; }
            public int sort_order { get; set; }
            public string image { get; set; }
        }

        public class OpencartCreateCategory
        {
            public List<OpencartCategory> category_description { get; set; }
            public int sort_order { get; set; }
            public int parent_id { get; set; }
            public int status { get; set; }
            public int column { get; set; }
            public int top { get; set; }
            public List<int> category_layout { get; set; }
        }

        public class OpencartCategoryList
        {
            public Dictionary<int?, List<OpencartCategory>> data { get; set; }
        }

        public class OpencartCategory
        {
            public int category_id { get; set; }
            public string name { get; set; }
            public string description { get; set; }
            public int language_id { get; set; }
            public string meta_description { get; set; }
            public string meta_keyword { get; set; }
            public string meta_title { get; set; }
            public int sort_order { get; set; }
            public int status { get; set; }
        }

        public class OpencartAffiliate
        {
            public string company { get; set; }
            public string website { get; set; }
            public string tracking { get; set; }
            public int commission { get; set; }
            public string tax { get; set; }
            public string cheque { get; set; }
            public string paypal { get; set; }
            public string bank_name { get; set; }
            public string bank_branch_number { get; set; }
            public string bank_swift_code { get; set; }
            public string bank_account_name { get; set; }
            public string bank_account_number { get; set; }
            public int status { get; set; }
            public string payment { get; set; }

        }

        public class OpencartSeoUrl
        {
            public string keyword { get; set; }
            public int language_id { get; set; }
            public int store_id { get; set; }

        }
        public class ProductQuantity
        {
            public int product_id { get; set; }

            [JsonConverter(typeof(NumericConverter<float>))]
            public float quantity { get; set; }
        }
    }
}
