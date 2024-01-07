using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class DnbCurrencyWrapper
    {
    }
    
    public class DnbCurrencyListResponseModel
    {
        public string currency { get; set; }
        public string country { get; set; }
        public string quoteCurrency { get; set; }
        public int unit { get; set; }
        public DateTime updatedDate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal buyRateCash { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal buyRateTransfer { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal changeInMidRate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal midRate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal previousMidRate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal sellRateCash { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal sellRateTransfer { get; set; }
    }

}