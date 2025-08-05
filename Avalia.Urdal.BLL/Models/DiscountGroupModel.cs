using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class DiscountGroupModel
    {
        public List<DiscountGroup> DiscountGroups { get; set; }
        public List<int> ModifiedRecords { get; set; }
    }
}
