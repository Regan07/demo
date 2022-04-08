using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ChecklistPdfTemplateFieldDataSet
    {
        public string Name { get; set; }
        public int Type { get; set; }
        public object Value { get; set; }
        public int selecttype { get; set; }
        public List<ChecklistFieldOptions> options { get; set; }
        public bool ismultiselect { get; set; }
    }

    public class ChecklistFieldOptions
    {
        public bool isactive { get; set; }
        public string label { get; set; }
        public string value { get; set; }
    }
}
