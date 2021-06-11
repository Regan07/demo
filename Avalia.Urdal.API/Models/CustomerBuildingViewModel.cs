using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class CustomerBuildingViewModel : CustomerBuilding
    {
        public string Customer_Name { get; set; }
        public List<Contact> Contacts_List { get; set; }
    }

}
