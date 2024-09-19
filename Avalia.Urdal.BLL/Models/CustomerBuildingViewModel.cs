using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class CustomerBuildingViewModel : CustomerBuilding
    {
        public string Customer_Name { get; set; }
        public int? Customer_CustomNumber { get; set; }
        public List<Contact> Contacts_List { get; set; }
    }

    public class CustomerBuildingsListRepsonseModel
    {
        public List<Building> Buildings { get; set; }
        public CustomerBuilding DefaultCustomerBuilding { get; set; }
    }
}
