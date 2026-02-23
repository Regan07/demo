using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class EventPaginationModel : Event
    {
        public string Location_Name { get; set; }
        public string Category_Name { get; set; }
        public string Status_Name { get; set; }
        public string Type_Name { get; set; }
        public int? Order_Number { get; set; }
        public string Order_Name { get; set; }
        public int Total { get; set; }
        public string ResponsibleName { get; set; }
        public string CustomerName { get; set; }
    }
}
