namespace Avalia.Urdal.BLL.Models
{
    public class ProductExportResultModel
    {
        public int Action { get; set; } //1-download, 2-mail
        public string FileName { get; set; }
        public string Base64 { get; set; }
    }
}
