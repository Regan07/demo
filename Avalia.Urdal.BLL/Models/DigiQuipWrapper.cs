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

        public List<DigiQuipIdentifier> identifiers { get; set; }
    }

    public class DigiQuipAssetFindOrCreate
    {
        public string brand { get; set; }
        public string model { get; set; }
        public string serial_number { get; set; }
    }

    public class DigiQuipAssetType
    {
        public string id { get; set; }
        public string brand { get; set; }
        public string model { get; set; }
    }

    public class DigiQuipIdentifier
    {
        public string source { get; set; }
        public string identity { get; set; }
        public string foreign_id { get; set; }
        public string type { get; set; }
    }
}
