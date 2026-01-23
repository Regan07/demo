using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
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
        public string OurReference_Name { get; set; }
        public string CreatedBy_Initial { get; set; }

        public string ContactName { get; set; }
        public string ContactEmail { get; set; }

        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int Customer_Custom_number { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public bool IsActive { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Ex_Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Incl_Vat { get; set; }
        public decimal? Total_Cost { get; set; }
        public decimal? Total_Invoiced_Cost { get; set; }
        public long? DeviationNumber { get; set; }
        public string DeviationTitle { get; set; }
        public string LeadName { get; set; }

        public string DeliveryAddress_Address1 { get; set; }
        public string DeliveryAddress_Address2 { get; set; }
        public string DeliveryAddress_City { get; set; }
        public string DeliveryAddress_Country { get; set; }
        public string DeliveryAddress_PostCode { get; set; }

        public string ProjectAddress_Address1 { get; set; }
        public string ProjectAddress_Address2 { get; set; }
        public string ProjectAddress_City { get; set; }
        public string ProjectAddress_Country { get; set; }
        public string ProjectAddress_PostCode { get; set; }

        public int? AttachmentsCount { get; set; }
        public string InvoiceToName { get; set; }
        public int? InvoiceTo_Custom_Number { get; set; }

        public DateTime? OfferSentAt { get; set; }
        public DateTime? FollowupSent { get; set; }
        public string FollowupSentType { get; set; }

        //
        public int? Equipment_Fabricate_Id { get; set; }
        public string Equipment_Fabricate_Name { get; set; }
        public int? Equipment_Model_Id { get; set; }
        public int? Equipment_Id { get; set; }
        public string Equipment_Model_Name { get; set; }
        public string Equipment_Serial_Number { get; set; }

        //
        public int? Total { get; set; }
        public string Currency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_ExVAT_NOK { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_InclVAT_NOK { get; set; }
        public bool SetSalePriceFromCostOnCustomer { get; set; }
        public string DeliveryTerms_Name { get; set; }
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
        public string EquipmentFabricateName { get; set; }
        public string EquipmentModelName { get; set; }
        public string EquipmentCategoryName { get; set; }
        public string BuildingName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Db { get; set; }

    }

    public class OfferPerProduct
    {
        public int Id { get; set; }
        public int OfferId { get; set; }
        public int? Product_Id { get; set; }
        public string Number { get; set; }
        public string Description { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Price { get; set; }
        public int StatusId { get; set; }
    }
    public class OfferPerProdctReportViewModel
    {
        public int? Product_Id { get; set; }
        public string Description { get; set; }
        public string Number { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceTotalSum { get; set; }
        public Dictionary<int, PriceAndPercentage> TotalByStatus { get; set; }
    }
    public class PriceAndPercentage
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Percentage { get; set; } // percentage from total
    }

}
