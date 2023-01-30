using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class EquipmentImageModel : EquipmentImage
    {
        public string Name { get; set; }
    }
    public class EquipmentImageSearchFilter
    {
        public string SearchText { get; set; }
        public string Equipment_Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Created_By { get; set; }
    }

    public class OfferImageModel : OfferImage
    {
        public string Name { get; set; }
    }
    public class OfferImageSearchFilter
    {
        public string SearchText { get; set; }
        public string Record_Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Created_By { get; set; }
    }
}
