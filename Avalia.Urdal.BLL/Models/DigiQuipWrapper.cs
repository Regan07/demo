using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class DigiQuipWrapper
    {
    }

    public class DigiQuipAuthResponse
    {
        public string access_token { get; set; }
        public double expires_in { get; set; }
    }

    public class DigiQuipAsset
    {
        public string id { get; set; }
        public DateTime created_at { get; set; }
        public string created_by { get; set; }
        public DateTime updated_at { get; set; }
        public string updated_by { get; set; }
        public string serial_number { get; set; }
        public int? production_year { get; set; }
        public string status { get; set; }
        public string asset_type_id { get; set; }
        public string responsible_person_id { get; set; }
    }

    public class DigiQuipAssetWithIdentifiers : DigiQuipAsset
    {
        public List<DigiQuipIdentifier> identifiers { get; set; }
    }

    public class DigiQuipAssetFindOrCreate
    {
        public string brand { get; set; }
        public string model { get; set; }
        public string serial_number { get; set; }
    }

    public class DigiQuipFindAsset
    {
        public string serial_number { get; set; }
    }

    public class DigiQuipAssetType
    {
        public string id { get; set; }
        public string brand { get; set; }
        public string model { get; set; }
    }

    public class DigiQuipOrganization
    {
        public string id { get; set; }
        public string name { get; set; }
        public string registration_number { get; set; }
        public string organization_type { get; set; }
        public string country { get; set; }
    }

    public class DigiQuipIdentifier
    {
        public string source { get; set; }
        public string identity { get; set; }
        public string foreign_id { get; set; }
        public string type { get; set; }
    }

    public class DigiQuipIdentifierWithExternalContent : DigiQuipIdentifier
    {
        public DigiQuipIdentifierExternalContent external_content { get; set; }
    }

    public class DigiQuipIdentifierExternalContent
    {
        public string Url { get; set; }
        public string Source { get; set; }
    }

    public class DigiQuipPerson
    {
        public string id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string date_of_birth { get; set; }
    }

    public class DigiQuipActionCreateModel
    {
        public string person_id { get; set; }
        public string organization_id { get; set; }
        public string performed_by_person { get; set; }
        public string performed_by_organization { get; set; }
        public string asset_id { get; set; }
        public string performed_at { get; set; }
        public string reference { get; set; }
        public string action_type { get; set; }
        public string action_subtype { get; set; }
        public string status { get; set; }
        public bool status_ok { get; set; }
        public bool status_use_ok { get; set; }
        public bool status_finalized { get; set; }
        public string status_valid_through { get; set; }
        public string source_system { get; set; }
        public string source_reference { get; set; }
        public object data { get; set; }
        public object meta_data { get; set; }
    }

    public class DigiQuipAction : DigiQuipActionCreateModel
    {
        public string id { get; set; }
    }

    public class DigiQuipDocument 
    { 
        public string id { get; set; }
        public string document_type { get; set; }
        public string file_name { get; set; }
        public string file_url { get; set; }
    }

    public class DigiQuipActionDocumentCreateModel
    {
        public string action_id { get; set; }
        public string document_id { get; set; }
        public string source_system { get; set; }
        public string source_reference { get; set;}
    }

    public class DigiQuipActionDocument : DigiQuipActionDocumentCreateModel
    {
        public string id { get; set; }
    }
}
