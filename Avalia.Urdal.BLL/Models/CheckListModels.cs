using System.Collections.Generic;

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
    }

    public class FormCopyToNewTenantModel
    {
        public string Form_Id { get; set; }
        public string TargetTenantAccessToken { get; set; }
    }
}
