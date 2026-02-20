using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class MachineServiceCheckpointLabelModel
    {
        public string label0 { get; set; }
        public string label1 { get; set; }
        public string label2 { get; set; }
        public string label3 { get; set; }
        public string explaination { get; set; }
    }
    public class ChecklistPaginationModel : CheckList
    {
        public string Updated_By_Name { get; set; }
        public string Created_By_Name { get; set; }
        public bool HasComments { get; set; }

        public int Total { get; set; }
    }

    public class ChecklistNameSyncRequestModel
    {
        public int ModuleId { get; set; }
        public int ModuleChecklistId { get; set; }
    }

    public class ChecklistNameSyncResponseModel
    {
        public string Name { get; set; }
        public bool? NameEdited { get; set; }

    }

    public class AllModuleChecklistPagiantionModel
    {
        public int Id { get; set; }
        public int? Checklist_Template_Id { get; set; }
        public int? Customer_Id { get; set; }
        public string Customer_Name { get; set; }
        public int Equipment_Id { get; set; }
        public string Equipment_Name { get; set; }
        public string Equipment_Number { get; set; }
        public string Equipment_Serial_Number { get; set; }
        public string Equipment_Barcode { get; set; }
        public string Equipment_Model_Name { get; set; }
        public string Equipment_Fabricate_Name { get; set; }
        public string Equipment_Info { get; set; }
        public string Equipment_Pnr { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Equipment_HourMeter { get; set; }
        public string Checklist_Id { get; set; }
        public string Name { get; set; }
        public string Form_Id { get; set; }
        public DateTime? Created_On { get; set; }
        public int Created_By { get; set; }
        public string Created_By_Name { get; set; }
        public string Created_By_Initial { get; set; }
        public string Created_By_CertificateNumber { get; set; }
        public DateTime? Updated_On { get; set; }
        public int Updated_By { get; set; }
        public string Updated_By_Name { get; set; }
        public string Updated_By_Initial { get; set; }
        public int Status { get; set; }
        public string SharePoint_Id { get; set; }
        public string AzureSharePath { get; set; }
        public int? Order_Number { get; set; }
        public string Order_Name { get; set; }
        public int Order_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DrainFill_DrainQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DrainFill_FillQty { get; set; }
        public string DrainFill_DrainProductNumber { get; set; }
        public string DrainFill_FillProductNumber { get; set; }

        public bool? IncludeFillAndDrain { get; set; }
        public string PdfTemplatePath { get; set; }
        public string TemplateOriginalName { get; set; }
        public bool? NameEdited { get; set; }
        public bool IsMachineServiceChecklist { get; set; }
        public bool? EnableVersion { get; set; }
        public DateTime? VersionDate { get; set; }
        public string VersionDocumentNumber { get; set; }
        public string CertificateNumber { get; set; }
        public string VersionNumber { get; set; }
        public string ChecklistHeader { get; set; }
        public string ChecklistFooter { get; set; }
        public bool IsBlikraComponent { get; set; }
        public bool? HasOpenDeviation { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ChecklistProgressPercentage { get; set; }
        public string MachineServiceRadioStatus { get; set; }
        public bool? AllowCustomizedChecklistDownloadName { get; set; }
        public string CustomizedChecklistDownloadName { get; set; }
        public bool? ShowCompleteActionOnInspection { get; set; }

        public int? DeviationId { get; set; }
        public long? DeviationNumber { get; set; }
        public string DeviationTitle { get; set; }

        public bool UpdateOrderOverview { get; set; }
        public bool IsManualSave { get; set; }
        public bool ShowWarningForOverview { get; set; }
        public string OrderOverviewProducts { get; set; }
        public string Equipment_SharePoint_Id { get; set; }
        public bool Is_User_Included_In_Order { get; set; }
        public int ChecklistModule { get; set; }
        public string Offer_SharePoint_Id { get; set; }
        public int Offer_Id { get; set; }
        public string Offer_Name { get; set; }
        public int? Offer_Number { get; set; }
        public int Total { get; set; }
        
        /* Inspection */
        public int Inspection_Id { get; set; }
        public string Inspection_Status { get; set; }
        public bool? IsInspectionFinalized { get; set; }
        public DateTime? LastInspected { get; set; }
        public DateTime? NextInspection { get; set; }
        public int? ControlTypeId { get; set; }

        // Hse checklist props
        public int? Category_Id { get; set; }
        public int? Period_Id { get; set; }
        public int? Assigned_To { get; set; }
        public string Assigned_To_Name { get; set; }
        public DateTime? Deadline_Date { get; set; }
        public string Category_Name { get; set; }
        public string Period_Name { get; set; }
        public bool? AllowFlexibleHeaderAndFooter  { get; set; }
        public int? HeaderId { get; set; }
        public int? FooterId { get; set; }
        public int? CertificateId { get; set; }
        public string CertificateLogo { get; set; }
        public bool? IsPdfLandscape { get; set; }
        public string CheckPointLabels { get; set; }
    }
}
