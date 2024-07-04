using System;

namespace Avalia.Urdal.DTO.Project
{
    public class ProjectPaginationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Number { get; set; }
        public int Customer_Id { get; set; }
        public string CustomerName { get; set; }
        public string ProjectLead_Name { get; set; }
        public int? ProjectLead_Id { get; set; }
        public string ResponsibleName { get; set; }
        public string Department_Name { get; set; }
        public int Responsible_Id { get; set; }
        public string SharePoint_Id { get; set; }
        public DateTime? StartDate { get; set; }
        public int? Status { get; set; }
        public string Description { get; set; }
        public string Status_Name { get; set; }
        public string Status_Color { get; set; }
        public bool IsActive { get; set; }
        public int? Total { get; set; }
    }
}
