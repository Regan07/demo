using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductPrintLabelModel
    {
        public List<int> ids { get; set; }
        public double width { get; set; }
        public double height { get; set; }
    }
}
