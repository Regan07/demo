using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class BulkUpdate
    {
        public List<int> ids { get; set; }
        public Dictionary<string, object> parameters { get; set; }
    }
}
