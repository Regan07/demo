using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Helpers
{
    public static class GraphTokenHelper
    {
        public static OAuthTokenResponse GetAccessTokenWithAuthorizationCode(string uri, string clientId,
            string ClientSecret, string authorizationCode, string redirectUri, string scope)
        {
            WebClient client = new WebClient();
            NameValueCollection values = new NameValueCollection
            {
                { "grant_type", "authorization_code" },
                { "client_id", clientId },
                { "client_secret", ClientSecret },
                { "code", authorizationCode },
                { "redirect_uri", redirectUri },
                { "scope", scope }
            };

            byte[] response = client.UploadValues(uri, "POST", values);
            return new OAuthTokenResponse(response);
        }

        public static OAuthTokenResponse GetAccessTokenWithRefreshToken(string uri, string clientId,
            string ClientSecret, string refreshToken, string redirectUri, string scope)
        {
            WebClient client = new WebClient();
            NameValueCollection values = new NameValueCollection
            {
                { "grant_type", "refresh_token" },
                { "client_id", clientId },
                { "client_secret", ClientSecret },
                { "refresh_token", refreshToken },
                { "redirect_uri", redirectUri },
                { "scope", scope }
            };

            byte[] response = client.UploadValues(uri, "POST", values);

            return new OAuthTokenResponse(response);
        }
    }

    public class OAuthTokenResponse
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public OAuthTokenResponse() { }

        /// <summary>
        /// Constructs an OAuthTokenResponse object from a byte array returned from ACS server.
        /// </summary>
        /// <param name="response">The raw byte array obtained from ACS.</param>
        public OAuthTokenResponse(byte[] response)
        {
            this.Data = JsonConvert.DeserializeObject<Dictionary<string, object>>(Encoding.UTF8.GetString(response));

            this.AccessToken = this.GetValue("access_token");
            this.RefreshToken = this.GetValue("refresh_token");
            this.TokenType = this.GetValue("token_type");
            this.Resource = this.GetValue("resource");
            this.UserType = this.GetValue("user_type");

            if (this.Data != null && this.Data.ContainsKey("expires_in"))
            {
                this.ExpiresIn = (long)this.Data["expires_in"];
            }
        }

        /// <summary>
        /// Gets the access token.
        /// </summary>
        public string AccessToken { get; private set; }

        public string RefreshToken { get; private set; }

        /// <summary>
        /// Gets the data parsed from raw response.
        /// </summary>
        public IDictionary<string, object> Data { get; }

        /// <summary>
        /// Gets the expires in Epoch time.
        /// </summary>
        public long ExpiresIn { get; }

        /// <summary>
        /// Gets the expires on Epoch time.
        /// </summary>
        public long ExpiresOn { get; }

        /// <summary>
        /// Gets the extended expires in Epoch time.
        /// </summary>
        public long ExtendedExpiresIn { get; }

        /// <summary>
        /// Gets the expires not before Epoch time.
        /// </summary>
        public long NotBefore { get; }

        /// <summary>
        /// Gets the resource.
        /// </summary>
        public string Resource { get; }

        /// <summary>
        /// Gets the token type.
        /// </summary>
        public string TokenType { get; }

        /// <summary>
        /// Gets the user type.
        /// </summary>
        public string UserType { get; }

        /// <summary>
        /// Gets a value from the Data by the key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>The value for the key if it exists, empty string otherwise.</returns>
        private string GetValue(string key)
        {
            if (this.Data.TryGetValue(key, out object value))
            {
                return value as string;
            }
            else
            {
                return string.Empty;
            }
        }
    }

}
