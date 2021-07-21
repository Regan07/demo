using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class SharePointGenerateTokenModel
    {
        public string BaseUrl { get; set; }
        public string SiteUrl { get; set; }
        public string Code { get; set; }
    }
}
