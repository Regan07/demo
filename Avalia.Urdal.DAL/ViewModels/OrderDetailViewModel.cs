using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderDetailViewModel : Order
    {
        public string CustomerName { get; set; }
        public string CustomerLanguage { get; set; }
        public int? Customer_Custom_Number { get; set; }
        public string CustomerOrganizationNumber { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
        public string ContactPhone_Dialcode { get; set; }
        public bool SetSalePriceFromCostOnCustomer { get; set; }

        public string InvoiceToName { get; set; }
        public int? InvoiceTo_Custom_Number { get; set; }

        public string CategoryName { get; set; }

        public string TypeName { get; set; }
        public bool TypeIsRental { get; set; }
        public bool? Type_SetEndDateAsEmpty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TypeDefaultHours { get; set; }
        public string TypeAvailableOrderTabs { get; set; }
        public string TypeAvailableOrderPanels { get; set; }

        public string StatusName { get; set; }
        public string StatusColor { get; set; }
        public bool? Status_RestrictInvoiceCreation { get; set; }
        public bool? Status_IsClosed { get; set; }
        public bool? Status_IsLocked { get; set; }
        public bool? Status_IsInternal { get; set; }
        public bool? Status_RestrictEditing { get; set; }

        public string StandardName { get; set; }
        public string ChecklistDefaultName { get; set; }

        public string MainOrderDetails { get; set; }

        public int? ProjectNumber { get; set; }
        public string ProjectName { get; set; }

        public string CreatedByName { get; set; }
        public string CreatedByInitial { get; set; }

        public new string EquipmentSerialNumber { get; set; } // override column from Order with more detailed context
        public string EquipmentNumber { get; set; }
        public int? EquipmentPnr { get; set; }
        public int? EquipmentId { get; set; }
        public string EquipmentMachine { get; set; }
        public string EquipmentFabricateName { get; set; }
        public string EquipmentModelName { get; set; }
        public string EquipmentSerialNumbersList { get; set; }

        public string CompletedByName { get; set; }
        public string CompletedByInitial { get; set; }

        public int? Child_OfferNumber { get; set; }
        public string Child_OfferName { get; set; }
        public int? Parent_OfferNumber { get; set; }
        public string Parent_OfferName { get; set; }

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

        public bool? OrderDetailReportExists { get; set; }
        public string InvoiceTo_OrganizationNumber { get; set; }
        public int? RestCreatedFrom_Id { get; set; }
        public string RestCreatedFrom_Number { get; set; }

        // 
        public string Outlook_SyncErrorLog {  get; set; }
    }

    public class RestOrderModel
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public DateTime? Created_On { get; set; }
        public int? Created_By { get; set; }
        public string Created_By_Name { get; set; }
    }
}
