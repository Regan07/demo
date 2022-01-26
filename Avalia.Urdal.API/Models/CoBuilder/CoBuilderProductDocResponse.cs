using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.CoBuilder
{
    public class CoBuilderProductDocResponse
    {
        public int ErrorCode { get; set; }
        public int Status { get; set; }
        public List<CoBuilderProductDocumentDetails> Documents = new List<CoBuilderProductDocumentDetails>();
    }
}
