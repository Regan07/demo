namespace Avalia.Urdal.BLL.Models
{
    public interface IGraphAPIConfiguration
    {
        string ClientId { get; set; }
        string SecretKey { get; set; }
        string SharePointPrincipal { get; set; }
        string Scopes { get; set; }
        string MSLoginUrl { get; set; }
        string MSTokenCreationUrl { get; set; }
        string GraphUrlToGetSite { get; set; }
        string CallbackUrl { get; set; }
        string CallbackUrlPWA { get; set; }
        string CallbackSharePointConfig { get; set; }
        string CommonRefererUrl { get; set; }
        string RoleManagementGraphUrl { get; set; }
    }

    public class GraphAPIConfiguration : IGraphAPIConfiguration
    {
        public string ClientId { get; set; }
        public string SecretKey { get; set; }
        public string SharePointPrincipal { get; set; }
        public string Scopes { get; set; }
        public string MSLoginUrl { get; set; }
        public string MSTokenCreationUrl { get; set; }
        public string GraphUrlToGetSite { get; set; }
        public string CallbackUrl { get; set; }
        public string CallbackUrlPWA { get; set; }
        public string CallbackSharePointConfig { get; set; }
        public string CommonRefererUrl { get; set; }
        public string RoleManagementGraphUrl { get; set; }
    }

    public interface IGraphAPIConfigForNewMsConsent
    {
        string ClientId { get; set; }
        string SecretKey { get; set; }
        string SharePointPrincipal { get; set; }
        string Scopes { get; set; }
        string MSLoginUrl { get; set; }
        string MSTokenCreationUrl { get; set; }
        string GraphUrlToGetSite { get; set; }
        string CallbackUrl { get; set; }
        string CallbackUrlPWA { get; set; }
        string CallbackSharePointConfig { get; set; }
    }

    public class GraphAPIConfigForNewMsConsent : IGraphAPIConfigForNewMsConsent
    {
        public string ClientId { get; set; }
        public string SecretKey { get; set; }
        public string SharePointPrincipal { get; set; }
        public string Scopes { get; set; }
        public string MSLoginUrl { get; set; }
        public string MSTokenCreationUrl { get; set; }
        public string GraphUrlToGetSite { get; set; }
        public string CallbackUrl { get; set; }
        public string CallbackUrlPWA { get; set; }
        public string CallbackSharePointConfig { get; set; }
    }

    public interface IMicrosoftIMAPConfig
    {
        string ClientId { get; set; }
        string SecretKey { get; set; }
        string Scopes { get; set; }
        string MSLoginUrl { get; set; }
        string MSTokenCreationUrl { get; set; }
        string CallbackUrl { get; set; }
        string PortalCallbackUrl { get; set; }
        string WEB_URL { get; set; }
    }

    public class MicrosoftIMAPConfig : IMicrosoftIMAPConfig
    {
        public string ClientId { get; set; }
        public string SecretKey { get; set; }
        public string Scopes { get; set; }
        public string MSLoginUrl { get; set; }
        public string MSTokenCreationUrl { get; set; }
        public string CallbackUrl { get; set; }
        public string PortalCallbackUrl { get; set; }
        public string WEB_URL { get; set; }
    }

}
