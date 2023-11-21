using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CCSheetPaginationModel : CCSheet
    {
        public decimal Total_Stock { get; set; }
        public decimal Difference { get; set; }
        public string WarehouseName { get; set; }
        public decimal Counted { get; set; }
        public decimal Total_Counted { get; set; }
        public string Type { get; set; }
        public int Total { get; set; }
    }
}
