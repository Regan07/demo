using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class BulkUpdate
    {
        public List<int> ids { get; set; }
        public Dictionary<string, object> parameters { get; set; }
    }
}
