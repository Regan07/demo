namespace Avalia.Urdal.API.Models
{
    public interface ISmtpConfiguration
    {
        string Server { get; }
        int Port { get; }
        bool UseSsl { get; set; }
        bool UseDefaultCredentials { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        string From { get; set; }
        string Dev_Team_Emails { get; set; }
        public string ApiKey { get; set; }
    }
}
