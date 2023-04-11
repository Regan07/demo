using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ChemicalListPaginationModel : ChemicalList
    {
        public string Supplier_Name { get; set; }
        public int Total { get; set; }
    }
}
