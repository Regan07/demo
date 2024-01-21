using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models.CoBuilder
{
    public class CoBuilderRequest
    {
        public List<string> productNumbers { get; set; }
        public string orderId { get; set; }
    }
}
