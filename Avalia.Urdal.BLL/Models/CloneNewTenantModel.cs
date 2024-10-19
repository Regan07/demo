using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class CloneNewTenantModel
    {
        public string CustomerDomain { get; set; }
        public string Name { get; set; }
        public string CustomerSubDomain { get; set; }

        public string SourceTenantDomain { get; set; }
        public string SourceBackupPath { get; set; }

        public bool CloneChecklistAsWell { get; set; }
    }
}
