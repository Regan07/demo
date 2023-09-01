using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class InternalEquipmentPaginationModel : InternalEquipment
    {
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
        public string ApprovedByName { get; set; }
        public string Type_Name { get; set; }
        public DateTime? Last_Visit { get; set; }
        public DateTime? Next_Visit { get; set; }
        public string Refrigerant_Name { get; set; }
        public string Responsible_Name { get; set; }
        public bool IsChecklistCreated { get; set; }
        public int Total { get; set; }
    }
}
