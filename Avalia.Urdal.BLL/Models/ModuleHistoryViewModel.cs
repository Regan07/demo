using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderHistoryViewModel : OrderHistory
    {
        public bool IsPropertyUpdate { get; set; }
        public string PropertyName { get; set; }
        public string PropertyOldValue { get; set; }
        public string PropertyNewValue { get; set; }
        public string UpdatedByCustomerName { get; set; }
    }
}
