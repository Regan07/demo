using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{

    public class InspectionStatusUpdateModel
    {
        public Inspection Inspection { get; set; }

        public int InspectionHistoryId { get; set; }
    }

    public class InspectionDetailViewModel : Inspection
    {
        public string Contact_Email { get; set; }
        public string Contact_FirstName { get; set; }
        public string Contact_LastName { get; set; }
        public string Contact_Phone { get; set; }
        public string Contact_Phone_Dialcode { get; set; }
        public string CustomerName { get; set; }
        public string Customer_Custom_Number { get; set; }

        public string CreatedByName { get; set; }
        public string CreatedByInitial { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedByInitial { get; set; }

        public string EquipmentNumber { get; set; }
        public string EquipmentName { get; set; }

        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        //
        public string EquipmentSerialNumber { get; set; }
        public string Barcode { get; set; }
        public int? EquipmentPnr { get; set; }
        public int? EquipmentCategoryId { get; set; }
        public int? EquipmentBuilding_Id { get; set; }
        public string EquipmentFabricate_Name { get; set; }
        public string EquipmentModel_Name { get; set; }
        public bool? UserHavePermissionOnEquipmentCategory { get; set; }
        //
        public int? ServiceInterval { get; set; }
        public string InspectedByName { get; set; }
        public int ChecklistsDefectCount { get; set; }
        public int ChecklistsDefectsApproved { get; set; }
        public bool HasIncompleteChecklists { get; set; }
        public int InspectionChecklistsCount { get; set; }
        public int NotCompletedChecklistsCount { get; set; }
        public string EquipmentFacilityAddress { get; set; }
        public int AttachmentsCount { get; set; }
        public int? InspectionHistoryId { get; set; }
    }


    public class EquipmentInspectionDetailViewModel : EquipmentInspectionDetail
    {
        public string Status { get; set; }
        public string ControlTypeName { get; set; }
        public int? InspectionId { get; set; }
    }
}
