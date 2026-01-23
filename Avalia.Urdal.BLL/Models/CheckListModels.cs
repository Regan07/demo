using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Avalia.Urdal.BLL.Models
{
    public class CheckListModels
    {
    }

    public class CheckListTemplate
    {
        public int Id { get; set; }
        public int Module { get; set; }
        public string Name { get; set; }
        public string JsonContent { get; set; }
        public int Status { get; set; }
    }

    public class EquipmentCheckListView
    {
        public string Json_Template { get; set; }
    }

    public class ChecklistSaveModel<T>
    {
        public T Checklist { get; set; }
        public string Html_Content { get; set; }
        public string ReportFileName { get; set; }
    }
    public class ChecklistAPISaveModel
    {
        public string _id { get; set; }
        public string Form_Id { get; set; }
        public string Data { get; set; }
    }

    public class AFForm
    {
        public string _id { get; set; }
        public string Name { get; set; }
        public string Pdf_Template { get; set; }
        public bool? Is_Active { get; set; }
        public string Pdf_Header { get; set; }
        public string Pdf_Footer { get; set; }

        public string Group_Id { get; set; }
    }
    public class ApiChecklistModel
    {
        public string _id { get; set; }
        public string Form_Id { get; set; }
        public string Title { get; set; }
        public string Data { get; set; }
        public string Cust_Prop1 { get; set; }
        public string Cust_Prop2 { get; set; }
        public string Cust_Prop3 { get; set; }
    }

    public class ChecklistOrderOverviewModel
    {
        public string Form_Id { get; set; }
        public string Form_Property_Id { get; set; }
        public List<int> ProductIds { get; set; }
        public int? Qty { get; set; }
    }

    public class ChecklistApiTenant
    {
        public string Domain { get; set; }
        public string AccessToken { get; set; }
        public string DBName { get; set; }
        public string ConnectionString { get; set; }
        public bool IsActive { get; set; }

        //
        public string AzureBlob_ConnectionString { get; set; }
        public string AzureBlob_ContainerName { get; set; }
    }

    public class FormCopyToNewTenantModel
    {
        public string Form_Id { get; set; }
        public string TargetTenantAccessToken { get; set; }
    }

    public class PreCreateUpdateEquipmentModel
    {
        public string ChecklistId { get; set; }
        public int ModuleId { get; set; }
        public List<PreCreateUpdateEquipmentValues> Values { get; set; }
    }

    public class PreCreateUpdateEquipmentValues
    {
        public string Field { get; set; }
        public string Value { get; set; }
    }

    public class PostCreateEquipmentModel
    {
        public virtual string Number { get; set; }
        public virtual string Machine { get; set; }
        public virtual string Serial_Number { get; set; }
        public virtual string Barcode { get; set; }
        public virtual string Agreement_Number { get; set; }
        public virtual string Info { get; set; }
        public virtual string Comment { get; set; }
        public virtual string Model_Details { get; set; }
        public virtual string Swl { get; set; }
        public virtual string Location { get; set; }
        public virtual int? CategoryId { get; set; }
        public virtual int? Fabricate_Id { get; set; }
        public virtual int? Model_Id { get; set; }
        public virtual int? Type_Id { get; set; }
        public virtual int? Building_Id { get; set; }
        public virtual int? Responsible_Id { get; set; }
        public virtual DateTime? Warrenty_Due { get; set; }
        public virtual DateTime? Install_Date { get; set; }
        public virtual DateTime? LastService { get; set; }
        public virtual DateTime? NextService { get; set; }
        public virtual DateTime? FollowUp { get; set; }
        public virtual bool? IsActive { get; set; }
        public virtual bool? IsServiceAgreement { get; set; }
        public virtual bool? DeactivateNotification { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Hours_Per_Visit { get; set; }
        public virtual int? Year { get; set; }
        public virtual int? ServiceInterval { get; set; }
        public virtual int? LeakInterval { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? HourMeter { get; set; }
        public virtual int? Pnr { get; set; }
        public int? Order_Id { get; set; }
    }
}