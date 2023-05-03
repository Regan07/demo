using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class TemplateVariablesView
    {
        public List<SharePointField> SharePointFields { get; set; }
        public List<SharePointField> ModuleFields { get; set; }
    }

}
