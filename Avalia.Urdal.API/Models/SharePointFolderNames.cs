using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class SharePointFolderNames : ISharePointFolderNames
    {
        public string CustomerFolder { get; set; }
        public string OrderFolder { get; set; }
        public string EquipmentFolder { get; set; }
        public string InternalEquipmentFolder { get; set; }
        public string HseFolder { get; set; }
        public string ChemicalListFolder { get; set; }
        public string ExpertiseFolder { get; set; }
        public string EventsFolder { get; set; }
        public string EmployeeFolder { get; set; }
        public string FacilityAddressFolder { get; set; }
        public string OfferFolder { get; set; }
        public string ProjectFolder { get; set; }

        public string TodoFolder { get; set; }
        public string ProductFolder { get; set; }
        public string DocumentTemplatesFolder { get; set; }
        public string ExpenseFolder { get; set; }
    }
}
