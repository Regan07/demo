using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ChecklistPaginationModel : CheckList
    {
        public string Updated_By_Name { get; set; }
        public string Created_By_Name { get; set; }

        public int Total { get; set; }
    }
}
