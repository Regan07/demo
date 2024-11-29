namespace Avalia.Urdal.BLL.Models
{
    public interface IUniMicroAPIConfiguration
    {
        string Uni_BaseUrl { get; set; }
        string DnB_BaseUrl { get; set; }
        //string ApiUrl { get; set; }
        //string AuthUrl { get; set; }
        string Scope { get; set; }
        string RedirectUrl { get; set; }
    }

    public class UniMicroAPIConfiguration : IUniMicroAPIConfiguration
    {
        public string Uni_BaseUrl { get; set; }
        public string DnB_BaseUrl { get; set; }
        //public string ApiUrl { get; set; }
        //public string AuthUrl { get; set; }
        public string Scope { get; set; }
        public string RedirectUrl { get; set; }
    }
}
