using Avalia.Urdal.API.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Helpers
{
    public static class GraphTokenHelper
    {
        public async static Task<MicrosoftAccessTokenResponse> GetAccessTokenWithAuthorizationCode(string uri, string clientId,
            string ClientSecret, string authorizationCode, string redirectUri, string scope)
        {
            HttpClient client = new HttpClient();
            List<KeyValuePair<string, string>> values = new List<KeyValuePair<string, string>>();
            values.Add(new KeyValuePair<string, string>("grant_type", "authorization_code"));
            values.Add(new KeyValuePair<string, string>("client_id", clientId));
            values.Add(new KeyValuePair<string, string>("client_secret", ClientSecret));
            values.Add(new KeyValuePair<string, string>("code", authorizationCode));
            values.Add(new KeyValuePair<string, string>("redirect_uri", redirectUri));
            values.Add(new KeyValuePair<string, string>("scope", scope));
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync(uri, content);
            var contents = await response.Content.ReadAsStringAsync();

            MicrosoftAccessTokenResponse accessTokenModel = null;
            if (response.IsSuccessStatusCode)
            {
                accessTokenModel = JsonConvert.DeserializeObject<MicrosoftAccessTokenResponse>(contents);
            }
            else
            {
                var errorObj = JsonConvert.DeserializeObject<MicrosoftExceptionModel>(contents);
                throw new System.Exception(errorObj.error_description);
            }

            return accessTokenModel;
        }

        public async static Task<MicrosoftAccessTokenResponse> GetAccessTokenWithRefreshToken(string uri, string clientId,
            string ClientSecret, string refreshToken, string redirectUri, string scope)
        {
            HttpClient client = new HttpClient();

            List<KeyValuePair<string, string>> values = new List<KeyValuePair<string, string>>();

            values.Add(new KeyValuePair<string, string>("grant_type", "refresh_token"));
            values.Add(new KeyValuePair<string, string>("client_id", clientId));
            values.Add(new KeyValuePair<string, string>("client_secret", ClientSecret));
            values.Add(new KeyValuePair<string, string>("refresh_token", refreshToken));
            values.Add(new KeyValuePair<string, string>("redirect_uri", redirectUri));
            values.Add(new KeyValuePair<string, string>("scope", scope));

            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync(uri, content);
            var contents = await response.Content.ReadAsStringAsync();

            MicrosoftAccessTokenResponse accessTokenModel = null;
            if (response.IsSuccessStatusCode)
            {
                accessTokenModel = JsonConvert.DeserializeObject<MicrosoftAccessTokenResponse>(contents);
            }
            else
            {
                var errorObj = JsonConvert.DeserializeObject<MicrosoftExceptionModel>(contents);
                throw new System.Exception(errorObj.error_description);
            }

            return accessTokenModel;
        }
    }

}
