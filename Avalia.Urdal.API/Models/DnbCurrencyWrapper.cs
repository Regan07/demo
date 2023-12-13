using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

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
        public decimal buyRateCash { get; set; }
        public decimal buyRateTransfer { get; set; }
        public decimal changeInMidRate { get; set; }
        public decimal midRate { get; set; }
        public decimal previousMidRate { get; set; }
        public decimal sellRateCash { get; set; }
        public decimal sellRateTransfer { get; set; }
    }

}