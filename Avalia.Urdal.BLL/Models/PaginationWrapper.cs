using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Microsoft.Graph;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.BLL.Models
{
    public class PaginationWrapper
    {

    }


    public class PaginationRequest
    {
        public bool descending { get; set; }
        public int page { get; set; }
        public int rowsPerPage { get; set; }
        public string sortBy { get; set; }
        public string search { get; set; }
    }

    public class ContactPaginationRequest : PaginationRequest
    {
        public string SyncStatus { get; set; }
        public List<int> Ids { get; set; }
    }

    public class BuildingPaginationRequest : PaginationRequest
    {
        public DateTime? From_Date { get; set; }
        public DateTime? To_Date { get; set; }
        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }
        public int? ServiceIntervalFrom { get; set; }
        public int? ServiceIntervalTo { get; set; }
    }

    public class SmsSentTrackPaginationRequest : PaginationRequest
    {
        public DateTime? SentOnFrom { get; set; }
        public DateTime? SentOnTo { get; set; }
        public List<int> ModuleIds { get; set; }
    }

    public class MailSentHistoryPaginationRequest : PaginationRequest
    {
        public DateTime? SentOnFrom { get; set; }
        public DateTime? SentOnTo { get; set; }
        public List<int> ModuleIds { get; set; }
        public List<string> Status { get; set; }
    }

    public class ProjectPaginationRequest : PaginationRequest
    {
        public int CustomerId { get; set; }
        public int ProjectLeadId { get; set; }
        public List<int> Status { get; set; }
        public List<int> ResponsibleId { get; set; }
    }

    public class OrderPaginationRequest : PaginationRequest
    {
        public int CustomerId { get; set; }
        public int? EquipmentId { get; set; }
        public List<int> ResponsibleId { get; set; }
        public List<int> ProjectLeadIds { get; set; }
        public List<int> OurReferenceIds { get; set; }
        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }
        public int? ProjectAddress_Id { get; set; }
        public List<int> TypeId { get; set; }
        public List<int> ProjectIds { get; set; }
        public List<int> Department_Ids { get; set; }
        public List<int> Status { get; set; }
        public List<int> Standard { get; set; }
        public bool OnlyHavingSupplierInvoices { get; set; }
        public bool HavingSupplierInvoicesOnly { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public List<int> Ids { get; set; }
        public bool? FromPwa { get; internal set; }
        public List<int> LatestBookingStatus { get; set; }
        public int? BookingSentConfirmation { get; set; }
        public bool? ShowInvoicedStateWithUninvoicedLinesOnly { get; set; }
        public int? ServiceContractId { get; set; }

        //
        public string OrderListType { get; set; }
        public bool? UserCanSeeUnAssigned { get; set; }
        public bool? UserCanSeeOthersOrder { get; set; }
        public int? UserId { get; set; }
        public List<string> CitiesFilter { get; set; }
        public bool? EnoughStockForPacking { get; set; }
        public virtual bool? CustomerWantServiceContract { get; set; }
        public string RentalInvoiceType { get; set; }
        // public bool OnlyMyOrders { get; set; }
        // public bool OnlyUnAssignedOrders { get; set; }
    }

    public class ProductPaginationRequest : PaginationRequest
    {
        public int TypeId { get; set; }
        public int GroupId { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public int WhatToShow { get; set; } //0=all, 1= packages , 2 =  products
        public int MainSupplier { get; set; }
        public int SubSupplier { get; set; }
        public int Status { get; set; }
        public int IsFavorite { get; set; }
        public int ShowStockItemOnly { get; set; }
        public int ShowRentItemOnly { get; set; }
        public string Type { get; set; }
        public int HasReplacement { get; set; }
        public int IsReplacement { get; set; }
        public int HasAlternatives { get; set; }
    }

    public class ChecklistTemplatePaginationRequest : PaginationRequest 
    {
        public List<int> ModuleIds { get; set; }
        public List<int> Status { get; set; }
    }

    public class ChecklistPaginationRequest : PaginationRequest
    {
        public int Module { get; set; }
        public int Module_Record_Id { get; set; }
        public int? Module_Checklist_Id { get; set; }
        public bool? From_CustomerPortal { get; set; }
        public int? ActiveUserId { get; set; }
        public int? InspectionType { get; set; } // -1 - all, 1 - yearly inspection, 2 - daily inspection
        public int? CustomerId { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> PeriodIds { get; set; }
        public List<int> Created_By { get; set; }
        public List<int> Updated_By { get; set; }
        public List<int> Assigned_To { get; set; }
        public int Status { get; set; } // -1 - all, 1 - not completed, 2- completed

        // Date filters
        public DateTime? Created_From { get; set; }
        public DateTime? Created_Till { get; set; }
        public DateTime? Updated_From { get; set; }
        public DateTime? Updated_Till { get; set; }
        public DateTime? Deadline_From { get; set; }
        public DateTime? Deadline_Till { get; set; }
        public List<int> ChecklistTemplateIds { get; set; }

        // For excel export
        public List<RecordIdAndModuleId> ChecklistsSelected { get; set; }
        // public int? ControlTypeId { get; set; }
        public List<int> ControlTypeIds { get; set; }
        public List<InspectionSettingFilter> InspectionFilters { get; set; }
        public string Locale { get; set; }
    }
    public class RecordIdAndModuleId
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
    }

    public class InternalEquipmentPaginationRequest : PaginationRequest
    {
        public int? Customer_Id { get; set; }
        public int? Order_Id { get; set; }
        public List<int> ResponsibleIds { get; set; }
        public int? FabricateId { get; set; }
        public int? ModelId { get; set; }
        public int? Type_Id { get; set; }
        public List<int> Type_Ids { get; set; }
        public DateTime? From_Date { get; set; }
        public DateTime? To_Date { get; set; }
        public int? Building_Id { get; set; }
        public bool? ServiceAgreement { get; set; }
        public int? PlannedFilter { get; set; }//1-unplanned, 2-planned in 3 months
        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }
        public DateTime? Followup_From { get; set; }
        public DateTime? Followup_To { get; set; }
        public string DistrictSearchTerm { get; set; }
        public int Status { get; set; } // -1 - All, 0 - InActive, 1 - Active
    }

    public class EquipmentPaginationRequest : PaginationRequest
    {
        public int? Customer_Id { get; set; }
        public int? Customer_CustomFieldId { get; set; }
        public List<int> Customer_Ids_For_CP { get; set; }//for customer portal
        public int? FabricateId { get; set; }
        public List<int> Responsible_Ids { get; set; }
        public List<int> FabricateIds { get; set; }
        public int? ModelId { get; set; }
        public List<int> ModelIds { get; set; }
        public int? OrderEquipmentStatusId { get; set; }
        public int? TypeId { get; set; }
        public List<int> TypeIds { get; set; }
        public int? Order_Id { get; set; }
        public int? Offer_Id { get; set; }
        public int? CustomerPriorityId { get; set; }
        public DateTime? From_Date { get; set; }
        public DateTime? To_Date { get; set; }
        public DateTime? LastVisitFromDate { get; set; }
        public DateTime? LastVisitToDate { get; set; }
        public int? Building_Id { get; set; }
        public int? Category_Id { get; set; }
        public bool? ServiceAgreement { get; set; }
        public bool? HasNoDefaultChecklistOnly { get; set; }
        public int? PlannedFilter { get; set; }//1-unplanned, 2-planned in 3 months
        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }
        public DateTime? Followup_From { get; set; }
        public DateTime? Followup_To { get; set; }
        public string DistrictSearchTerm { get; set; }
        public bool AvailableForRental { get; set; }
        public int? EquipmentAreaId { get; set; }
        public int? ServiceContractId { get; set; }
        public int? Status { get; set; } // 1 : active, 0 : in active, -1 : all
        public List<int> Ids { get; set; }
        public List<string> InspectionStatuses { get; set; }
        public List<int> OwnStatusIds { get; set; }
        public List<EquipmentDetailFilter> DetailFilters { get; set; }
        public List<int> LatestBookingStatus { get; set; }
        public List<InspectionSettingFilter> InspectionFilters { get; set; }
        public string Number { get; set; }
        public List<string> CitiesFilter { get; set; }
        public DateTime? Warrantydue_From { get; set; }
        public DateTime? Warrantydue_To { get; set; }
        public string Vin { get; set; }
        public bool? CustomTickbox { get; set; }
    }

    public class EquipmentDetailFilter
    {
        public int? EquipmentDetailId { get; set; }
        public string EquipmentDetailText { get; set; }
        public decimal? EquipmentDetailNumericValueFrom { get; set; }
        public decimal? EquipmentDetailNumericValueTill { get; set; }
        // public string EquipmentDetailOptionValue { get; set; }
        public string EquipmentDetailOptionValues { get; set; }
    }

    public class InspectionSettingFilter
    {
        public int? InspectionControlTypeId { get; set; }
        public DateTime? NextVisitFrom { get; set; }
        public DateTime? NextVisitTo { get; set; }
        public DateTime? LastVisitFrom { get; set; }
        public DateTime? LastVisitTo { get; set; }
        public List<string> InspectionStatus { get; set; }

        // followings used for apis
        public bool? IsFilterApplied { get; set; }
        public List<int> FilteredEquipmentIds { get; set; }
    }

    public class ToDoPaginationRequest : PaginationRequest
    {

    }
    public class OfferPaginationRequest : PaginationRequest
    {
        public int CustomerId { get; set; }
        public int? LeadId { get; set; }
        public int TypeId { get; set; }
        public int? ServiceContractId { get; set; }
        public bool? ShowOnlyHavingOrder { get; set; }
        public DateTime? CreatedOnFrom { get; set; }
        public DateTime? CreatedOnTill { get; set; }
        public List<int> Status { get; set; }
        public List<int> ProjectLeadIds { get; set; }
        public List<int> OurReferenceIds { get; set; }
    }

    public class ExpensePaginationRequest : PaginationRequest
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTil { get; set; }
        public int CreatedBy { get; set; }
        public int? ProjectId { get; set; }
        public int? OrderId { get; set; }
        public List<int> PaymentTypeIds { get; set; }
        public int? BookedStatus { get; set; }
    }

    public class ToDoSearchPaginationRequest : PaginationRequest
    {
        public int assignedTo { get; set; }
        public List<string> taskStatus { get; set; }
        public string dueDate { get; set; }
        public int? ProjectId { get; set; }
        public int? CustomerId { get; set; }
        public int? EquipmentId { get; set; }
        public int? InternalEquipment_Id { get; set; }
        public List<int> HSECircleIds { get; set; }
    }


    public class CustomerPaginationRequest : PaginationRequest
    {
        public List<int> ContactTypes { get; set; } // -1 - All, 1 - Enterprice customer, 2 - Supplier, 3- Private customer
        public int? Status { get; set; } // -1 - All, 0 - InActive, 1 - Active
        public List<int> ResponsibleIds { get; set; }
        public List<int> Ids { get; set; }
        public int CustomerPriority { get; set; }
        public DateTime? NextVisitFrom { get; set; }
        public DateTime? NextVisitTill { get; set; }
        public int? MeetingTypeId { get; set; }
        public int? MeetingStatusId { get; set; }
        public bool? HavingWithPastIncompleteAppointment { get; set; }
        public List<int> SecondaryResponsibleIds { get; set; }
        public int? ShowRecordsByResponsibleFor { get; set; }
        public bool ShowAvailable { get; set; }
        public bool ShowOnlyAvailable { get; set; }
        public int? CustomerClub { get; set; } // -1 - All, 0 - InActive, 1 - Active
        public bool GlobalSearchCustomerName { get; set; }

        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }

        public DateTime? LastNoteAddedAt_From { get; set; }
        public DateTime? LastNoteAddedAt_To { get; set; }
        public DateTime? LastInvoiceDateFrom { get; set; }
        public DateTime? LastInvoiceDateTo { get; set; }
        public DateTime? LastServiceDateFrom { get; set; }
        public DateTime? LastServiceDateTo { get; set; }
        public DateTime? NextServiceDateFrom { get; set; }
        public DateTime? NextServiceDateTo { get; set; }
        public List<int> LatestBookingStatus { get; set; }
        public List<string> CitiesFilter { get; set; }
    }

    public class EventPaginationRequest : PaginationRequest
    {
        public List<int> LocationIds { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> Status { get; set; }
        public List<int> Severity { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime? DeadlineTo { get; set; }
        public List<int> ResponsibleIds { get; set; }
        public List<int> Ids { get; set; }
        public int Type { get; set; }
        public int Projectid { get; set; }
        public int BuildingId { get; set; }
        public int CustomerId { get; set; }
    }

    public class InvoicePaginationRequest : PaginationRequest
    {
        public string Status { get; set; }
        public int? OrderId { get; set; }
        public int? CustomerId { get; set; }
        public int? ProjectId { get; set; }
        public int ProjectLeadId { get; set; }
        public List<int> Department_Ids { get; set; }
        public List<int> InvoiceToIds { get; set; }
        public List<int> OrderCustomerIds { get; set; }
        public DateTime? InvoiceDateFrom { get; set; }
        public DateTime? InvoiceDateTill { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTill { get; set; }

        //[JsonConverter(typeof(NumericConverter<decimal?>))]
        public string TotalExVatFrom { get; set; }

       // [JsonConverter(typeof(NumericConverter<decimal?>))]
        public string TotalExVatTo { get; set; }
        public int? Completion_Type { get; set; }
        public string MailStatus { get; set; }
        public List<int> SalesAccountIds { get; set; }
        public bool? AkontoInvoiceOnly { get; set; }
    }


    public class DeviationMeasurePaginationRequest : PaginationRequest
    {
        public DateTime? DeadlineFrom { get; set; }
        public DateTime? DeadlineTo { get; set; }
        public int? UserId { get; set; }
        public int? DeviationId { get; set; }
    }

    public class ExpertisePaginationRequest : PaginationRequest
    {
        public int? UserId { get; set; }
        public int? TypeId { get; set; }
        public DateTime? ExpiresFrom { get; set; }
        public DateTime? ExpiresTo { get; set; }
        public int? ProgressId { get; set; }
        public int? SubtypeId { get; set; }
    }

    public class ChemicalListPaginationRequest : PaginationRequest
    {
        public int supplierid { get; set; }
        public string SubstitutionStateFilter { get; set; }
        public DateTime? Revision_From { get; set; }
        public DateTime? Revision_To { get; set; }
        public List<int> Risk_Ids { get; set; }
        public List<int> Danger_Ids { get; set; }
        public List<int> Category_Ids { get; set; }
    }

    public class ProductBatchHistoryPaginationRequest : PaginationRequest
    {
        public int ProductId { get; set; }
    }

    public class WarehouseOrderPaginationResponse
    {
        public IEnumerable<WarehouseOrderPaginationModel> Items { get; set; }
        public int Total { get; set; }
    }

    public class StckPaginationResponse
    {
        public List<StockWrapper> Items { get; set; }
        public int Total { get; set; }
    }

    public class WarehouseOrderPaginationRequest : PaginationRequest
    {
        public List<string> type { get; set; }
        public List<string> status { get; set; }
        public List<int> products { get; set; }
        public List<int> ids { get; set; }
        // New: filter by WarehouseOrderType IDs (matches stored proc @type JSON int array)
        public List<int> typeIds { get; set; }
        // Optional: Search by ProductNumber in WarehouseOrderItem
        public string searchByProductNumber { get; set; }
    }

    public class CCSheetPaginationRequest : PaginationRequest
    {
        public int CCSheetId { get; set; }
        public int LocationId { get; set; }
        public bool GetOnlyMismatching { get; set; }
    }

    public class CCSheetListPaginationRequest : PaginationRequest
    {
        public List<string> Statuses { get; set; }
        public List<int> Warehouses { get; set; }
    }

    public class ProductionPaginationRequest : PaginationRequest
    {
        public List<int> AssignedToId { get; set; }
        public List<int> TypeId { get; set; }
        public List<int> Status { get; set; }
    }

    public class LeadPaginationRequest : PaginationRequest
    {
        public List<int> ResponsibleIds { get; set; }
        public List<string> Cities { get; set; }
        public List<string> IndustryCodes { get; set; }
        public List<int> StatusIds { get; set; }
        public List<int> SecondaryStatusIds { get; set; }
        public DateTime? AppointmentFrom { get; set; }
        public DateTime? AppointmentTill { get; set; }
        public DateTime? NextVisitFrom { get; set; }
        public DateTime? NextVisitTill { get; set; }
        public List<int> SecondaryResponsibleIds { get; set; }
        public int? ZipFrom { get; set; }
        public int? ZipTo { get; set; }
        public int? ShowRecordsByResponsibleFor { get; set; }
        public bool ShowAvailable { get; set; }
        public bool ShowOnlyAvailable { get; set; }
        public int? EmployeesCountFrom { get; set; }
        public int? EmployeesCountTill { get; set; }

        public DateTime? LastUpdatedOnFrom { get; set; }
        public DateTime? LastUpdatedOnTill { get; set; }
        public List<int> LeadIds { get; set; }
    }

    public class BackgroundJobPaginationRequest : PaginationRequest
    {
        public List<string> Status { get; set; }
        public List<string> Action { get; set; }
        public List<int> CreatedBy { get; set; }
        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTill { get; set; }
    }

    public class AppointmentPaginationRequest : PaginationRequest
    {
        public List<int> AppointmentForIds { get; set; }
        public List<int> OrderIds { get; set; }
        public List<int> TypeIds { get; set; }
        public List<int> StatusIds { get; set; }
        public List<int> LeadIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTill { get; set; }
        public bool? MyAppointmentsOnly { get; set; }
    }
    public class NotePaginationRequest : PaginationRequest
    {
        public DateTime? Created_From { get; set; }
        public DateTime? Created_Till { get; set; }
        public List<int> CreatedByIds { get; set; }
    }
    public class LeadNotePaginationRequest : NotePaginationRequest
    {
        public List<int> OrderIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> LeadIds { get; set; }
        public List<int> EmployeeIds { get; set; }
        public List<int> AppointmentIds { get; set; }
        public List<int> EquipmentIds { get; set; }
        public List<int> TaskIds { get; set; }
    }

    public class InspectionSearchRequest : PaginationRequest
    {
        public int? EquipmentId { get; set; }
        public int? OrderId { get; set; }
        // public string Status { get; set; }
        public int? CustomerId { get; set; }
        public int? InspectedBy { get; set; }
        public int? EquipmentAreaId { get; set; }
        public List<int> OrderDepartmentIds { get; set; }
        public List<string> Status { get; set; }
        public bool? WithoutOrderOnly { get; set; }

        public DateTime? InspectionDate_From { get; set; }
        public DateTime? InspectionDate_Till { get; set; }

        public DateTime? NextInspectionDate_From { get; set; }
        public DateTime? NextInspectionDate_Till { get; set; }

        public DateTime? OrderDate_From { get; set; }
        public DateTime? OrderDate_Till { get; set; }

        public int? TypeId { get; set; }
        public int? WorkTypeId { get; set; }
        public int? HavingOrderFilter { get; set; }

    }

    public class BookingPaginationRequest : PaginationRequest
    {
        public int? CustomersAcceptedCount { get; set; }
    }

    public class SupplierInvoicePaginationRequest : PaginationRequest
    {
        public List<int> OrderIds { get; set; }
        public List<int> ProjectIds { get; set; }
        public int? IsImported { get; set; }
        public bool? IsDeleted { get; set; }
        public int? ClarificationStatus { get; set; }
    }
}
