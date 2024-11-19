using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;

namespace Avalia.Urdal.BLL.Models
{
    public class ServiceContractPaginationRequest : PaginationRequest
    {
        public int? CustomerId { get; set; }
        public int? FacilityId { get; set; }
        public int? Id { get; set; }
        public List<int> Ids { get; set; }
        public int? TypeId { get; set; }
        public List<int> TypeIds { get; set; }
        public int? StatusId { get; set; }
        public List<int> StatusIds { get; set; }
        public bool? FixedPriceAgreement { get; set; }
    }

    public class ServiceContractMaxCount
    {
        public int? Count { get; set; }
    }
}
