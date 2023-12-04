using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OfferPaginationModel : Offer
    {
        public int Child_OrderNumber { get; set; }
        public string Child_OrderName { get; set; }
        public int Parent_OrderNumber { get; set; }
        public string Parent_OrderName { get; set; }
        public string Buildings { get; set; }
        public string CreatedBy_Name { get; set; }
        public string Type_Name { get; set; }
        public string ProjectLead_Name { get; set; }
        public string CreatedBy_Initial { get; set; }
        public string CustomerName { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public bool IsActive { get; set; }
        public decimal? Total_Ex_Vat { get; set; }
        public decimal? Total_Incl_Vat { get; set; }
        public long? DeviationNumber { get; set; }
        public string DeviationTitle { get; set; }
        public string LeadName { get; set; }

        public string DeliveryAddress_Address1 { get; set; }
        public string DeliveryAddress_Address2 { get; set; }
        public string DeliveryAddress_City { get; set; }
        public string DeliveryAddress_Country { get; set; }
        public string DeliveryAddress_PostCode { get; set; }

        public int? Total { get; set; }
    }

    public class ReportResultOffer : Offer
    {
        public string CreatedByName { get; set; }
        public string CreatedByInitial { get; set; }
        public string ProjectLead_Name { get; set; }
        public int? StatusName { get; set; }
        public string TypeName { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }

        public string CustomerName { get; set; }
        public decimal Total_Cost { get; set; }
        public decimal Total_Db { get; set; }

    }

    public class OfferPerProduct
    {
        public int? OfferStatus { get; set; }
        public int? Product_Id { get; set; }
        public string Description { get; set; }
        public string Number { get; set; }
        public decimal Price { get; set; } // Sum incl.vat
    }
    public class OfferPerProdctReportViewModel
    {
        public int? Product_Id { get; set; }
        public string Description { get; set; }
        public string Number { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ProductPriceByStatus> PriceByStatusList { get; set; }

    }
    public class ProductPriceByStatus
    {
        public int StatusId { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public decimal Price { get; set; }
        public decimal Percentage { get; set; } // percentage from total
    }

}
