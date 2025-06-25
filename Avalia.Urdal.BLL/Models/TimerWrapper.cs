using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;

namespace Avalia.Urdal.BLL.Models
{
    public class TimerCheckRequest
    {
        public int ModuleId { get; set; }
        public int RecordId { get; set; }
        public int UserId { get; set; }
        public bool? StoppedBySystem { get; set; }
    }
}
