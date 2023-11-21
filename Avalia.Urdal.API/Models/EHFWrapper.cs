using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class EHFWrapper
    {
    }

    public class EHFDigicareUploadResponse
    {
        public string success { get; set; }
        public List<string> errors { get; set; }
    }
}
