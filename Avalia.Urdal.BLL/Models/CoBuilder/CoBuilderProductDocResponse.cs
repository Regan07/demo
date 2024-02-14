using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models.CoBuilder
{
    public class CoBuilderProductDocResponse
    {
        public int ErrorCode { get; set; }
        public int Status { get; set; }
        public List<CoBuilderProductDocumentDetails> Documents = new List<CoBuilderProductDocumentDetails>();
    }
}
