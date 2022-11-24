using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OfferPaginationModel : Offer
    {
        public int OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string Status_Name { get; set; }
        public bool IsActive { get; set; }
        public float? Total_Ex_Vat { get; set; }
        public float? Total_Incl_Vat { get; set; }
        public int? Total { get; set; }
    }
}
