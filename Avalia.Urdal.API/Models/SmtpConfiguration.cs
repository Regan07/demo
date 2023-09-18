namespace Avalia.Urdal.API.Models
{
    public class SmtpConfiguration : ISmtpConfiguration
    {
        public string Server { get; set; }
        public int Port { get; set; }
        public bool UseSsl { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string From { get; set; }
        public string Dev_Team_Emails { get; set; }
        public string Smtp2GoApiKey { get; set; }
        public string Smtp2GoApiBaseUrl { get; set; }
    }
}
