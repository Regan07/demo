using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ModuleImageSearchFilter
    {
        public string SearchText { get; set; }
        public int Record_Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Created_By { get; set; }
    }

    public class OrderImageModel : OrderImage
    {
        public string Name { get; set; }

        // checklist columns
        public string ChecklistId { get; set; }
        public string ChecklistDocumentId { get; set; }
    }

    public class EquipmentImageModel : EquipmentImage
    {
        public string Name { get; set; }
        // checklist columns
        public string ChecklistId { get; set; }
        public string ChecklistDocumentId { get; set; }
    }
    
    public class OfferImageModel : OfferImage
    {
        public string Name { get; set; }
        // checklist columns
        public string ChecklistId { get; set; }
        public string ChecklistDocumentId { get; set; }
    }
}
