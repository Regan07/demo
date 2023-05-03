namespace Avalia.Urdal.API.Models.WebPage
{
    public class WebPageModel
    {
        public int WebPageId { get; set; }
        public string Name_EN { get; set; }
        public string Name_NO { get; set; }
        public string Name_PO { get; set; }
        public string Name_SW { get; set; }
        public string Icon { get; set; }
        public int? Order_No { get; set; }
    }
}
