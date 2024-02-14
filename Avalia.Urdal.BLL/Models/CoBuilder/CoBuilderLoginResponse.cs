using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.BLL.Models.CoBuilder
{
    public class CoBuilderLoginResponse
    {
        public string ErrorCode { get; set; }
        public string Status { get; set; }
        public string AdminName { get; set; }
        public string CanWrite { get; set; }
        public string CompanyName { get; set; }
        public string ContactId { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double ExpiresIn { get; set; }
        public Boolean IsLoggedWithPROWorkplaceSubscription { get; set; }
        public Boolean MissingPROAPPAuthorization { get; set; }
        public string ResetTokenData { get; set; }
        public string TokenData { get; set; }
    }
}
