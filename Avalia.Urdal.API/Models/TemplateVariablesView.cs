using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class TemplateVariablesView
    {
        public List<SharePointField> SharePointFields { get; set; }
        public List<SharePointField> ModuleFields { get; set; }
    }

}
