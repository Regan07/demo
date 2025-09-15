using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class PeppolLookupDocType
    {
        public string scheme { get; set; }
        public string value { get; set; }
    }

    public class PeppolLookupEntity
    {
        public List<PeppolLookupName> name { get; set; }
        public string countryCode { get; set; }
        public string regDate { get; set; }
    }

    public class PeppolLookupMatch
    {
        public PeppolLookupParticipantID participantID { get; set; }
        public List<PeppolLookupDocType> docTypes { get; set; }
        public List<PeppolLookupEntity> entities { get; set; }
    }

    public class PeppolLookupName
    {
        public string name { get; set; }
    }

    public class PeppolLookupParticipantID
    {
        public string scheme { get; set; }
        public string value { get; set; }
        public bool isoffline { get; set; } = false; // Default value set to false
    }

    public class PeppolLookupModel
    {
        public string version { get; set; }

        [JsonProperty("total-result-count")]
        public int? totalresultcount { get; set; }

        [JsonProperty("used-result-count")]
        public int? usedresultcount { get; set; }

        [JsonProperty("result-page-index")]
        public int? resultpageindex { get; set; }

        [JsonProperty("result-page-count")]
        public int? resultpagecount { get; set; }

        [JsonProperty("first-result-index")]
        public int? firstresultindex { get; set; }

        [JsonProperty("last-result-index")]
        public int? lastresultindex { get; set; }

        [JsonProperty("query-terms")]
        public string queryterms { get; set; }

        [JsonProperty("creation-dt")]
        public DateTime? creationdt { get; set; }
        public List<PeppolLookupMatch> matches { get; set; }
    }
}
