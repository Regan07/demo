using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class HtmlContentModel
    {
        public string Content { get; set; }
        public string VisibleFileName { get; set; }
        public bool IsLandscape { get; set; }
        public string FileName { get; set; }
    }
}
