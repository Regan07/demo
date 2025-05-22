using DigitoolService.Lib.Model;

namespace DigitoolService.Lib.Helper
{
    public static class DigitoolAuthTokenHelper
    {
        public static string Authenticate(string customerSubDomain, string baseUrl, string username, string password)
        {
            string accessToken = null;

            UserModel userModel = new UserModel
            {
                UserName = username,
                Password = password,
                CustomerDomain = customerSubDomain
            };

            ServiceCallHelper<AuthResponse> authResponse = new ServiceCallHelper<AuthResponse>(baseUrl, $"api/auth", null, userModel, false);

            if (authResponse.Response != null)
            {
                accessToken = authResponse.Response.token;
            }

            return accessToken;
        }

        public static string AuthenticateForLakks(string apiUrl, string customerSubDomain, string username, string password)
        {
            string accessToken = null;

            var baseUrl = apiUrl;

            UserModel userModel = new UserModel
            {
                UserName = username,
                Password = password,
                CustomerDomain = customerSubDomain
            };

            ServiceCallHelper<AuthResponse> authResponse = new ServiceCallHelper<AuthResponse>(baseUrl, $"api/auth", null, userModel, false);

            if (authResponse.Response != null)
            {
                accessToken = authResponse.Response.token;
            }

            return accessToken;
        }
    }

}
