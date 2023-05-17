using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class BoligmappaWrapper
    {

    }

    class BoligmappaAuthTokenResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string refresh_token { get; set; }
        public string scope { get; set; }
    }

    public class BoligmappaListResponse<T>
    {
        public bool success { get; set; }
        public List<T> response { get; set; }
    }

    public class BoligmappaPlant
    {
        public string boligmappaNumber { get; set; }
        public int plantId { get; set; }
        public DateTime createdDate { get; set; }
        public string type { get; set; }
        public BoligmappaProperty property { get; set; }
        public BoligmappaBuilding building { get; set; }
    }

    public class BoligmappaProperty
    {
        public string unitNumber { get; set; }
        // public object share { get; set; }
        public BoligmappaAddress address { get; set; }
    }

    public class BoligmappaBuilding
    {
        public int buildingNumber { get; set; }
        public List<BoligmappaAddress> addresses { get; set; }
    }

    public class BoligmappaAddress
    {
        // public object id { get; set; }
        public int houseNumber { get; set; }
        public string houseSubNumber { get; set; }
        public string streetName { get; set; }
        public string postalCode { get; set; }
        public string postalPlace { get; set; }
    }
}
