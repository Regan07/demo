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

    public class FikenContact
    {
        public string Name { get; set; }
        public string email { get; set; }
        public int organizationNumber { get; set; }
        public int contactId { get; set; }
        public int phoneNumber { get; set; }
        public int memberNumber { get; set; }
        public bool customer { get; set; }
        public bool supplier { get; set; }
        public long bankAccountNumber { get; set; }
        public List<FikenContactPerson> contactPerson { get; set; }
        public string currency { get; set; }
        public string language { get; set; }
        public bool inactive { get; set; }
        public int daysUntilInvoicingDueDate { get; set; }
        public FikenAddress address { get; set; }
        public List<string> groups { get; set; }
        public List<FikenDocument> documents { get; set; }
        public List<FikenNote> notes { get; set; }
    }

    public class FikenContactPerson
    {
        public string name { get; set; }
        public string email { get; set; }
        public int phoneNumber { get; set; }
        public FikenAddress address { get; set; }
    }

    public class FikenAddress
    {
        public string streetAddress { get; set; }
        public string streetAddressLine2 { get; set; }
        public string city { get; set; }
        public int postCode { get; set; }
        public string country { get; set; }
    }

    public class FikenDocument
    {
        public int identifier { get; set; }
        public object downloadUrl { get; set; }
        public object downloadUrlWithFikenNormalUserCredentials { get; set; }
        public string comment { get; set; }
        public string type { get; set; }
    }

    public class FikenNote
    {
        public string author { get; set; }
        public string note { get; set; }
    }
}
