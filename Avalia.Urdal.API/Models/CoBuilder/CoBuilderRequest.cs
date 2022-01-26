using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models.CoBuilder
{
    public class CoBuilderRequest
    {
        public List<string> productNumbers { get; set; }
        public string orderId { get; set; }
    }
}
