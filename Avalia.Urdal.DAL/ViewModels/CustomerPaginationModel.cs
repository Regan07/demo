using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CustomerPaginationModel : Customer
    {
        public string ResponsibleName { get; set; }
        public int Total { get; set; }
    }
}
