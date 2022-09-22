using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO.Offer
{
    public class OfferPaginationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Number { get; set; }
        public int Customer_Id { get; set; }
        public int OrderId { get; set; }
        public int OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime? StartDate { get; set; }
        public int? Status { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public float? Total_Ex_Vat { get; set; }
        public float? Total_Incl_Vat { get; set; }
        public int? Total { get; set; }
    }
}
