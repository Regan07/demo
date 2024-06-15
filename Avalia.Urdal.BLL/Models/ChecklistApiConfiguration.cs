namespace Avalia.Urdal.BLL.Models
{
    public interface IChecklistApiConfiguration
    {
        string Url { get; set; }
        string SuperAdminAuthToken { get; set; }
    }

    public class ChecklistApiConfiguration : IChecklistApiConfiguration
    {
        public string Url { get; set; }
        public string SuperAdminAuthToken { get; set; }
    }
}
