using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class EquipmentDetailViewModel : Equipment
    {
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
        public string Type_Name { get; set; }
        public string Checklist_Name { get; set; }
        public string Refrigerant_Name { get; set; }
        public string Customer_Name { get; set; }
        public string Building_Name { get; set; }
        public string Responsible_Name { get; set; }
        public string CategoryName { get; set; }
        public string UpdatedByName { get; set; }
        public bool? Is_Approved { get; set; }
        public string EquipmentInspectionStatus { get; set; }
        public int EquipmentInspectionId { get; set; }

    }
}
