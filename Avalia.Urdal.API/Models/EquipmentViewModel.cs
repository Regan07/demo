using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;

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
        public bool IsDailyChecklistCreated { get; set; }
        public string EquipmentInspectionStatus { get; set; }

        public int EquipmentInspectionId { get; set; }
    }

    public class EquipmentViewForRental : Equipment
    {
        public string Title { get; set; }
        public decimal ProductSalePrice { get; set; }
        public decimal ProductSalePrice_Month { get; set; }
        public decimal ProductInsuranceRate { get; set; }
        public decimal PriceInclInsuranceAndVat { get; set; }
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
    }



    public class EquipmentViewWithChecklists
    {
        public EquipmentPaginationModel Equipment { get; set; }
        public List<EquipmentChecklistViewModel> Checklists { get; set; }
    }

    public class EquipmentCustomerSendSmsModel : MultipleIntIds
    {
        public string Body { get; set; }
        public List<string> Phone_Numbers { get; set; }
    }
}
