using System;

namespace Avalia.Urdal.BLL.Models
{
    public class EquipmentSearchRequest
    {
        public string SearchTerm { get; set; }
        public int? CustomerId { get; set; }
        public int? Limit { get; set; }
    }
}
