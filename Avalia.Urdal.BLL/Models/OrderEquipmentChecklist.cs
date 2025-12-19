using System;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{

    public class OrderEquipmentChecklistRenameModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool NameEdited { get; set; }

    }

    public class ChecklistRenameModel
    {
        public int ModuleChecklistId { get; set; }
        public int ModuleId { get; set; }
        public string Name { get; set; }
    }

    public class ChecklistStatusModel
    {
        public int ModuleChecklistId { get; set; }
        public int ModuleId { get; set; }
        public int Status { get; set; }
        public bool? UpdateOrderOverview { get; set; }
    }

    public class ChecklistPdfUploadModel
    {
        public int ModuleChecklistId { get; set; }
        public int ModuleId { get; set; }
        public string FileName { get; set; }
    }

    public class OrderEquipmentChecklist : EquipmentChecklistViewModel
    {
        public string Equipment_SharePoint_Id { get; set; }
        public bool Is_User_Included_In_Order { get; set; }
    }

    

    public class EquipmentChecklistViewModel
    {
        public int Id { get; set; }
        public int Equipment_Id { get; set; }
        public string Equipment_Name { get; set; }
        public string Equipment_Number { get; set; }
        public string Equipment_Serial_Number { get; set; }
        public string Equipment_Barcode { get; set; }
        public string Equipment_Model_Name { get; set; }
        public string Equipment_Fabricate_Name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Equipment_HourMeter { get; set; }
        public string Checklist_Id { get; set; }
        public string Name { get; set; }
        public string Form_Id { get; set; }
        public DateTime? Created_On { get; set; }
        public int Created_By { get; set; }
        public string Created_By_Name { get; set; }
        public string Created_By_Initial { get; set; }
        public DateTime? Updated_On { get; set; }
        public int Updated_By { get; set; }
        public string Updated_By_Name { get; set; }
        public string Updated_By_Initial { get; set; }
        public int Status { get; set; }
        public string SharePoint_Id { get; set; }

        public int? Order_Number { get; set; }
        public string Order_Name { get; set; }
        public int Order_Id { get; set; }

        public bool? IncludeFillAndDrain { get; set; }
        public DrainFillViewModel DrainFill { get; set; }
        public string PdfTemplatePath { get; set; }
        public string TemplateOriginalName { get; set; }
        public bool? NameEdited { get; set; }
        public bool IsMachineServiceChecklist { get; set; }
        public string ChecklistHeader { get; set; }
        public string ChecklistFooter { get; set; }
        public bool IsBlikraComponent { get; set; }
        public bool? HasOpenDeviation { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ChecklistProgressPercentage { get; set; }
        public string MachineServiceRadioStatus { get; set; }
        public bool? AllowCustomizedChecklistDownloadName { get; set; }
        public string CustomizedChecklistDownloadName { get; set; }

        public int? DeviationId { get; set; }
        public long? DeviationNumber { get; set; }
        public string DeviationTitle { get; set; }

        public bool UpdateOrderOverview { get; set; }
        public bool IsManualSave { get; set; }
        public bool ShowWarningForOverview { get; set; }
        public string OrderOverviewProducts { get; set; }
        public int ChecklistModule { get; set; }

        public int? DefectCounts { get; set; }
        public int? DefectsApproved { get; set; }
        public int? Checklist_Template_Id { get; set; }
        public virtual bool? AllowFlexibleHeaderAndFooter { get; set; }
        public virtual int? CertificateId { get; set; }
        public string CertificateLogo { get; set; }
        public virtual int? HeaderId { get; set; }
        public virtual int? FooterId { get; set; }
        public string CheckPointLabels { get; set; }
    }
    public class OfferChecklistViewModel : OrderEquipmentChecklist
    {
        public string Offer_SharePoint_Id { get; set; }
        public int Offer_Id { get; set; }
        public string Offer_Name { get; set; }
        public int? Offer_Number { get; set; }
    }

    public class EquipmentInspectionChecklistViewModel : EquipmentChecklist
    {
        public virtual int Inspection_Id { get; set; }
        public virtual int? Module { get; set; }
        public virtual int? ChecklistModule { get; set; }
        public virtual string PdfTemplatePath { get; set; }
        public virtual string TemplateOriginalName { get; set; }
        public virtual string ChecklistHeader { get; set; }
        public virtual string ChecklistFooter { get; set; }
        public virtual int? Defect1TotalCount { get; set; }
        public virtual int? Defect2TotalCount { get; set; }
        public virtual int? DefectCounts { get; set; } // Defects3TotalCount
        public virtual int? DefectsApproved { get; set; }
        // 
        public string Created_By_Name { get; set; }
        public string Created_By_Initial { get; set; }
        public string Updated_By_Name { get; set; }
        public string Updated_By_Initial { get; set; }

        //

        public bool IsMachineServiceChecklist { get; set; }
        public bool IsBlikraComponent { get; set; }
        public bool? AllowCustomizedChecklistDownloadName { get; set; }
        public string CustomizedChecklistDownloadName { get; set; }
        public bool IsManualSave { get; set; }

        // 
        public string Inspection_ControlNumber { get; set; }
    }


    public class InspectionChecklistViewModel : OrderEquipmentChecklist
    {
        public string Inspection_SharePoint_Id { get; set; }
        public int Inspection_Id { get; set; }
        public int? Inspection_ControlNumber { get; set; }
    }
    public class AllModulesChecklists : OfferChecklistViewModel
    {

    }

    public class DMSFileRefModel
    {
        public string SharePoint_Id { get; set; }
        public string AzureSharePath { get; set; }
    }

    public class AllModuleChecklistCommonModule
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int Offer_Id { get; set; }
        public string Checklist_Id { get; set; }
        public string Name { get; set; }
        public string Form_Id { get; set; }
        public DateTime? Updated_On { get; set; }
        public int? Updated_By { get; set; }
        public int? Status { get; set; }
        public string SharePoint_Id { get; set; }
        public bool? IncludeFillAndDrain { get; set; }
        public int? Checklist_Template_Id { get; set; }
        public bool? NameEdited { get; set; }
        public string AzureSharePath { get; set; }
        public bool? Is_Approved { get; set; }
        public int? Created_By { get; set; }
        public DateTime? Created_On { get; set; }
        public bool? HasOpenDeviation { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ChecklistProgressPercentage { get; set; }
        public int? DeviationId { get; set; }
        public bool? ShowWarningForOverview { get; set; }
        public string OrderOverviewProducts { get; set; }
    }

}
