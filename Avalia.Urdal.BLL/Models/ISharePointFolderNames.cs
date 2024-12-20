namespace Avalia.Urdal.BLL.Models
{
    public interface ISharePointFolderNames
    {
        string CustomerFolder { get; set; }
        string OrderFolder { get; set; }
        string EquipmentFolder { get; set; }
        string InternalEquipmentFolder { get; set; }
        string HseFolder { get; set; }
        string ChemicalListFolder { get; set; }
        string ExpertiseFolder { get; set; }
        string EventsFolder { get; set; }
        string EmployeeFolder { get; set; }
        string FacilityAddressFolder { get; set; }
        string OfferFolder { get; set; }
        string ProjectFolder { get; set; }
        string TodoFolder { get; set; }
        string ProductFolder { get; set; }
        string DocumentTemplatesFolder { get; set; }
        string ExpenseFolder { get; set; }
        string ProductionFolder { get; set; }
        string ProcessFolder { get; set; }
        string LeadFolder { get; set; }
        string InspectionFolder { get; set; }
        string ServiceContractFolder { get; set; }
    }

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
        public string ProductionFolder { get; set; }
        public string ProcessFolder { get; set; }
        public string InspectionFolder { get; set; }
        public string LeadFolder { get; set; }
        public string ServiceContractFolder { get; set; }
    }
}
