namespace Avalia.Urdal.API.Models
{
    public class ProductExportResultModel
    {
        public int Action { get; set; } //1-download, 2-mail
        public string FileName { get; set; }
    }
}
