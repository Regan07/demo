using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class Api1881Wrapper
    {
    }

    public class Api1881ResponseModel
    {
        public List<Api1881Contact> contacts { get; set; }
    }

    public class Api1881Contact
    {
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string organizationNumber { get; set; }
        public string infoUrl { get; set; }
        public string postCode { get; set; }
        public string postArea { get; set; }
        public Api1881Geography geography { get; set; }
        public Api1881LegalInformation legalInformation { get; set; }
        public List<Api1881ContactPoint> contactPoints { get; set; }
        public bool namealreadyexists { get; set; }
    }

    public class Api1881Geography
    {
        public string municipality { get; set; }
        public string county { get; set; }
        public string region { get; set; }
        public Api1881Address address { get; set; }
    }

    public class Api1881Address
    {
        public string street { get; set; }
        public string houseNumber { get; set; }
        public string postCode { get; set; }

        public string entrance { get; set; }
        public string postArea { get; set; }
        public string addressString { get; set; }
    }

    public class Api1881ContactPoint
    {
        public string type { get; set; }
        public string value { get; set; }
    }

    public class Api1881LegalInformation
    {
        public Api1881PostAddress postAddress { get; set; }
    }

    public class Api1881PostAddress
    {
        public string postCode { get; set; }
        public string postArea { get; set; }
        public string number { get; set; }
        public string text { get; set; }
        public string prefix { get; set; }
    }

    public class Webhook1881RequestModel
    {
        public WebhookModelFor1881 message { get; set; }
    }

    public class WebhookModelFor1881
    {
        public string name { get; set; }
        public string org { get; set; }
        public string ip { get; set; }
        public string payload { get; set; }
    }
}
