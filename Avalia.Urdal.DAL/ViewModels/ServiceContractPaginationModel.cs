using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ServiceContractPaginationModel : ServiceContract
    {
        public string CustomerName { get; set; }
        public string BuildingName { get; set; }
        public string TypeName { get; set; }
        public int? Total { get; set; }
    }
}
