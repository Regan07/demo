using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class NorgesBankCurrencyWrapper
    {
    }

    public class NorgesBankResponseModel
    {
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public DateTime ValidFrom { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ExchangeRate { get; set; }
        public DateTime? NorgesBankLastUpdatedDate { get; set; }
    }
}