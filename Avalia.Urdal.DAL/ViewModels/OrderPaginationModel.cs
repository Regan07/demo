using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderPaginationModel : Order
    {
        public string CustomerName { get; set; }
        public string Contact_FirstName { get; set; }
        public string Contact_LastName { get; set; }
        public string ProjectLead_Name { get; set; }
        public string ProjectLead_DepartmentIds { get; set; }
        public string ResponsibleName { get; set; }
        public string Type { get; set; }
        public string Standard { get; set; }
        public string DepartmentName { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public string Status_IsInternal { get; set; }
        public string Participant_Name { get; set; }
        public string OurReference_Name { get; set; }
        public string ProjectAddress_Info { get; set; }
        public string Buildings { get; set; }
        public bool IsActive { get; set; }

        public int? Equipment_Fabricate_Id { get; set; }
        public string Equipment_Fabricate_Name { get; set; }
        public int? Equipment_Model_Id { get; set; }
        public int? Equipment_Id { get; set; }
        public string Equipment_Model_Name { get; set; }
        public string Equipment_Serial_Number { get; set; }

        public int? Is_My_Order { get; set; } // 1-myorder, 2-unassigned,
        public int? Is_UnAssigned { get; set; } // 1-myorder, 2-unassigned,
        public int Is_My_Order_Or_UnAssigned { get; set; } // 1-myorder, 2-unassigned,
        public int? NewSupplierInvoicesCount { get; set; }

        public int? ResponsibleStatus_UserId { get; set; }
        public int? ResponsibleStatus_State { get; set; }

        public int? CurrentUserParticipantStatus_UserId { get; set; }
        public int? CurrentUserParticipantStatus_State { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Ex_Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Incl_Vat { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Uninvoiced_Total_Ex_Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Uninvoiced_Total_Incl_Vat { get; set; }


        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_DG { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost_NOK { get; set; }
        public decimal? Total_Invoiced_Cost { get; set; }

        public int? Total { get; set; }
        public bool OrderHasIncompleteChecklists { get; set; }

        public string ProjectName { get; set; }
        public int ProjectNumber { get; set; }
        public int? UpcomoingTaskId { get; set; }
        public bool? IsMyOrder { get; set; }
        public int? Total_UninvoicedRows_Count { get; set; }
        public bool? HavingDraftInvoice { get; set; }
        public DateTime? UpcomoingTaskDueDate { get; set; }
        public DateTime? LastSmsSent { get; set; }
        public DateTime? LastMailSent { get; set; }
        public int? BookingId { get; set; }
        public int? CustomerBookingId { get; set; }
        public int? LatestBookingStatus { get; set; }
        public int? BookingSentConfirmation { get; set; }
        public string Currency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_ExVAT_NOK { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_InclVAT_NOK { get; set; }

        public bool? EnoughStockForPacking { get; set; }

        public string DuettOrderNumber { get; set; }
        public string DeliveryTerms_Name { get; set; }
    }

    public class OrderPaginationModelWithCompleted : OrderPaginationModel
    {
        public bool? IsCompleted { get; set; }
    }

    public class CustomerOpenOrderViewModel
    {
        public virtual int Id { get; set; }
        public virtual int CustomerId { get; set; }
        public virtual int? Number { get; set; }
        public virtual string Name { get; set; }
        public virtual int? Status { get; set; }

    }

    public class UserActiveOrderPaginationModel
    {
        public virtual int Id { get; set; }
        public virtual int CustomerId { get; set; }
        public virtual int? Number { get; set; }
        public virtual string Name { get; set; }
        public virtual DateTime? StartDate { get; set; }
        public virtual DateTime? EndDate { get; set; }
        public virtual int? Category_Id { get; set; }
        public virtual int? Status { get; set; }
        public virtual int? Type_Id { get; set; }
        public virtual int? Responsible_Id { get; set; }
        public virtual string Description { get; set; }
        // public virtual DateTime? Updated_On { get; set; }
        // public virtual int? Updated_By { get; set; }
        // public virtual string SharePoint_Id { get; set; }
        // public virtual string SharePoint_Link { get; set; }
        // public virtual string Tasks_Performed { get; set; }
        public virtual string Heading { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
        public string CustomerName { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public bool OrderHasIncompleteChecklists { get; set; }
        public virtual string StartAt { get; set; }
        public virtual string EndAt { get; set; }

    }
}
