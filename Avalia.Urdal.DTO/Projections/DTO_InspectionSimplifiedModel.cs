namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_InspectionChecklistSimplifiedModel : DTO_IdEntity
    {
        public string Checklist_Id { get; set; }
        public string Form_Id { get; set; }
        public int Checklist_Template_Id { get; set; }
        public string ChecklistHeader { get; set; }
    }
    public class DTO_InspectionSimplifiedModel : DTO_IdEntity
    {
        public string SharePointId { get; set; }
        public string AzurePath { get; set; }
    }
}
