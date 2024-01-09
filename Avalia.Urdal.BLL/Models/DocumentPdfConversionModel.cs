using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class DocumentPdfConversionModel
    {
        public string DocumentId { get; set; }
        public string ParentSharePointId { get; set; }
        public string ParentRecordId { get; set; }
        public Dictionary<string, object> Properties { get; set; }
    }
}
