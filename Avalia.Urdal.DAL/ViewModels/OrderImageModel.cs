using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class OrderImageModel : OrderImage
    {
        public string Name { get; set; }
    }
    public class OrderImageSearchFilter
    {
        public string SearchText { get; set; }
        public string Order_Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Created_By { get; set; }
    }
}
