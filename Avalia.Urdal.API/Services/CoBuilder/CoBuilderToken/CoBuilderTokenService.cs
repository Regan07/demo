using Avalia.Urdal.API.Models.CoBuilder;
using Avalia.Urdal.API.Models.CoBuilder.Configurations;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken
{
    public class CoBuilderTokenService : ICoBuilderTokenService
    {
        private readonly IMemoryCache cache;
        private readonly ICoBuilderAPIConfiguration _cobuilderAPIConfiguration;
        // https://referbruv.com/blog/posts/using-imemorycache-for-token-caching-in-an-aspnet-core-application
        public CoBuilderTokenService(IMemoryCache cache, ICoBuilderAPIConfiguration cobuilderAPIConfiguration)
        {
            this.cache = cache;
            _cobuilderAPIConfiguration = cobuilderAPIConfiguration;
        }

        public async Task<string> GetTokenAsync()
        {
            string token = string.Empty;

            // if cache doesn't contain 
            // an entry called TOKEN
            // error handling mechanism is mandatory
            if (!cache.TryGetValue("CoBuilder_TOKEN", out token))
            {
                var tokenmodel =await this.GetTokenFromApi();

                // keep the value within cache for 
                // given amount of time
                // if value is not accessed within the expiry time
                // delete the entry from the cache
                var options = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(
                              TimeSpan.FromSeconds(tokenmodel.ExpiresIn));

                cache.Set("CoBuilder_TOKEN", tokenmodel.Value, options);

                token = tokenmodel.Value;
            }

            return token;
        }

        private async Task<TokenData> GetTokenFromApi()
        {
            // get api implementation happens here
            CoBuilderLoginResponse loginResponse = null;
            TokenData tokenData = new TokenData();
            try
            {
                HttpClient client = new HttpClient();
                var queryString = HttpUtility.ParseQueryString(string.Empty);
                var uri = _cobuilderAPIConfiguration.ApiUrl + "/login?username=" + _cobuilderAPIConfiguration.UserName + "&password=" + _cobuilderAPIConfiguration.Password;
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    loginResponse = await response.Content.ReadAsAsync<CoBuilderLoginResponse>();
                    tokenData.ExpiresIn = loginResponse.ExpiresIn;
                    tokenData.Value = loginResponse.TokenData;
               
                }
                return tokenData;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occured GetToken : " + Convert.ToString(ex));
                return tokenData;
            }
            
        }
    }
    class TokenData
    {
        public string Value { get; set; }
        public double ExpiresIn { get; set; }
    }
}
