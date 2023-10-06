using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ModuleImagesWrapper
    {
       
    }

    public class ModuleImageProperties
    {
        public string FileExtension { get; set; }
        public string TakenWith { get; set; }
        public string BlobUrl { get; set; }
        public DateTime? TakenAt { get; set; }
    }
}
