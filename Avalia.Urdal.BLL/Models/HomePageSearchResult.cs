namespace Avalia.Urdal.BLL.Models
{
    public class HomePageSearchResult
    {
        public int Module { get; set; }
        public int Id { get; set; }
        public int? Daily_Checklist_Id { get; set; }
    }

    public class EquipmentSearchResult
    {
        public bool CanCreateDailyChecklist { get; set; }
        public HomePageSearchResult SearchResult { get; set; }
    }
}
