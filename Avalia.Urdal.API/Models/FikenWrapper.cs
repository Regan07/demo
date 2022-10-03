using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class FikenWrapper
    {

    }

    public class FikenCompany
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public string OrganizationNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CreationDate { get; set; }
    }
}
