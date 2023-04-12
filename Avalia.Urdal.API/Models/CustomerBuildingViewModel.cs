using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class CustomerBuildingViewModel : CustomerBuilding
    {
        public string Customer_Name { get; set; }
        public List<Contact> Contacts_List { get; set; }
    }

}
