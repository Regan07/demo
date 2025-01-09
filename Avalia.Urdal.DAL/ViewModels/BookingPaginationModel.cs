using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class BookingPaginationModel : Booking
    {
        public int? CustomersAcceptedCount { get; set; }
        public int? CustomersCount { get; set; }
        public int? CustomersAcceptedPercentage { get; set; }
        public int? Total { get; set; }
    }
}
