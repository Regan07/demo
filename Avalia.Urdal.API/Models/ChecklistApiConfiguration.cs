using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IChecklistApiConfiguration
    {
        string Url { get; set; }
        string AuthToken { get; set; }
    }

    public class ChecklistApiConfiguration : IChecklistApiConfiguration
    {
        public string Url { get; set; }
        public string AuthToken { get; set; }
    }
}
