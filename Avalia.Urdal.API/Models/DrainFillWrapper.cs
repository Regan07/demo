using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class DrainFillWrapper
    {
        
    }

    public class DrainFillViewModel : DrainFill
    {
        public string UserInitial { get; set; }
        public string DrainProductNumber { get; set; }
        public string FillProductNumber { get; set; }
    }

    public class DrainFillReportResult
    {
        public Equipment Equipment { get; set; }
        public EquipmentType EquipmentType { get; set; }
        public EquipmentFabricate EquipmentFabricate { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public Building Building { get; set; }
        public Refrigerant Refrigerant { get; set; }
        public Customer Customer { get; set; }
        public List<DrainFillViewModel> DrainFills { get; set; }
    }
}
