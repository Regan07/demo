using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{

    public class EquipmentSelectSearchResult
    {
        public int Id { get; set; }
        public string Machine { get; set; }
        public string Number { get; set; }
        public int? Pnr { get; set; }
        public string Serial_Number { get; set; }
        public int? Model_Id { get; set; }
        public int? Fabricate_Id { get; set; }
        public string Model_Name { get; set; }
        public string Fabricate_Name { get; set; }
        public int? Customer_Id { get; set; }
    }
    public class EquipmentPaginationModel : Equipment
    {
        public string Building_Name { get; set; }
        public string Building_Zip { get; set; }
        public string Building_City { get; set; }
        public string Customer_Name { get; set; }
        public int? Customer_Custom_Number { get; set; }
        public string Customer_Phone { get; set; }
        public string Customer_Email { get; set; }
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
        public string Category_Name { get; set; }
        public DateTime? Last_Visit { get; set; }
        public DateTime? Next_Visit { get; set; }
        public DateTime? ScheduledDate { get; set; } // added recently on 20.02.2024
        public string Refrigerant_Name { get; set; }
        public bool IsChecklistCreated { get; set; }
        public string Order_Project_Lead_Name { get; set; }
        public string Type_Name { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int? CustomerPriorityId { get; set; }
        public string CustomerPriorityName { get; set; }
        public string Customer_District_Address { get; set; }

        public int? EquipmentStatusId { get; set; }
        public string EquipmentStatus { get; set; }
        public bool RentedOut { get; set; }
        public string EquipmentInspectionStatus { get; set; }
        public int RentedOrderId { get; set; }
        public int RentedOrderNumber { get; set; }
        public string RentedOrderName { get; set; }
        public string RentedOrderYourReference { get; set; }
        public string RentedOrderSharepointId { get; set; }
        public int RentedOrderResponsibleId { get; set; }
        public string RentedOrderParticipant { get; set; }
        public int RentedOrderProjectLead { get; set; }
        public int RentedOrderStatus { get; set; }
        public string RentedOrderCustomerName { get; set; }
        public int RentedOrderCustomerId { get; set; }
        public int? OffersCount { get; set; }
        public DateTime? LastNoteAddedAt { get; set; }
        public string Status_Name { get; set; } // EquipmentOwnStatus
        public string EquipmentOwnStatus_Color { get; set; } // EquipmentOwnStatus
        public string EquipmentDetail { get; set; }
        public string InspectionTypes { get; set; }
        public DateTime? LastSmsSent { get; set; }
        public DateTime? LastMailSent { get; set; }
        public string Responsible_Name { get; set; }
        public int? BookingId { get; set; }
        public int? CustomerBookingId { get; set; }
        public int? LatestBookingStatus { get; set; }
        public string EquipmentAreaName { get; set; }
        public string ServiceContractIds { get; set; }
        public string Number { get; set; }
        public List<ServiceContract> ServiceContracts { get; set; }
        public int LatestOpenOrderId { get; set; }
        public int LatestOpenOrderNumber { get; set; }
        public string LatestOpenOrderName { get; set; }
        //
        // public int Total { get; set; }
    }

    public class EquipmentDetailFilteredResponseModel
    {
        public int EquipmentId { get; set; }
        public int EquipmentDetailId { get; set; }
        public string InputType { get; set; }
        public string EquipmentDetailText { get; set; }
        public decimal? EquipmentDetailNumericValue { get; set; }
        public string EquipmentDetailOptionValue { get; set; }
        public bool IsFilterSucceed { get; set; }
    }
}
