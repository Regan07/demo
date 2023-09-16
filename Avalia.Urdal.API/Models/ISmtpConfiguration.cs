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
        string Smtp2GoApiKey { get; set; }
        string Smtp2GoApiBaseUrl { get; set; }
    }
}
