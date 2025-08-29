using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class ModuleIdAndRecordId
    {
        public int ModuleId { get; set; }
        public int RecordId { get; set; }
    }

    public class ModuleRecordInfo
    {
        public string ModuleName { get; set; }
        public string RecordInfo { get; set; }
        public int RecordId { get; set; }
    }
}
