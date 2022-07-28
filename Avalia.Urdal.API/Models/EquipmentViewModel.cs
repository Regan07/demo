using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class EquipmentViewModel : Equipment
    {
        public string Model_Name { get; set; }
        public string Fabricate_Name { get; set; }
    }

    public class EquipmentViewWithBuilding : Equipment
    {
        public Building Building { get; set; }
        public User UpdatedByUser { get; set; }
        public DateTime? Next_Visit { get; set; }
        public DateTime? Last_Visit { get; set; }
    }

    public class EquipmentViewWithChecklists
    {
        public EquipmentPaginationModel Equipment {get;set;}
        public List<EquipmentChecklistViewModel> Checklists { get; set; }
    }
}
