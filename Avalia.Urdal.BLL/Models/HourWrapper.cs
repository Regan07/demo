using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class HourRequest : Hour
    {
        public int? PackageId { get; set; }
    }
}
