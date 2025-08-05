namespace Avalia.Urdal.BLL.Models
{
    public interface IUniMicroAPIConfiguration
    {
        string Uni_BaseUrl { get; set; }
        string DnB_BaseUrl { get; set; }
        //string ApiUrl { get; set; }
        public string Uni_AuthUrl { get; set; }
        string DnB_Scope { get; set; }
        string Uni_Scope { get; set; }
        string RedirectUrl { get; set; }
    }

    public class UniMicroAPIConfiguration : IUniMicroAPIConfiguration
    {
        public string Uni_BaseUrl { get; set; }
        public string DnB_BaseUrl { get; set; }
        //public string ApiUrl { get; set; }
        public string Uni_AuthUrl { get; set; }
        public string DnB_Scope { get; set; }
        public string Uni_Scope { get; set; }
        public string RedirectUrl { get; set; }
    }
}
