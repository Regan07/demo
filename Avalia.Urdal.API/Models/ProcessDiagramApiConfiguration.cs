namespace Avalia.Urdal.API.Models
{
    public interface IProcessDiagramApiConfiguration
    {
        string Url { get; set; }
        string AuthToken { get; set; }
    }

    public class ProcessDiagramApiConfiguration : IProcessDiagramApiConfiguration
    {
        public string Url { get; set; }
        public string AuthToken { get; set; }
    }
}
