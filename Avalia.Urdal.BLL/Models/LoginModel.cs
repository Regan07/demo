using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class LoginModel
    {
        public string CustomerDomain { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Code { get; set; }
        public bool FromPwa { get; set; }
    }

    public class SwithTenantRequest
    {
        public string Domain { get; set; }
        public bool FromPwa { get; set; }
    }

    public class AvailableTenantsViewModel
    {
        public string Name { get; set; }
        public string CustomerDomain { get; set; }
        public string Domain { get; set; }
    }

    public class AuthUserInfoModel
    {
        public CommonSetting CommonSetting { get; set; }
        public TaskModuleSetting TaskModuleSetting { get; set; }
        public SystemConfigViewModel SystemConfiguration { get; set; }
        public IEnumerable<string> Integrations { get; set; }
        public List<string> Permissions { get; set; }
        public IEnumerable<Notification> Notifications { get; set; }
        public UserMobileAppMenusResponse MobileAppMenus { get; set; }
        public ChecklistApiSetting ChecklistApiConfig { get; set; }
        public Dictionary<string, string> SystemConfiguration_V2 { get; set; }
        public bool? EnabledQuarterlyInvoicing { get; set; }
    }

    public class AuthUserInfoRequestModel
    {
        public string Locale { get; set; }
    }

    public  class TestDecimalModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Price { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public virtual float? FloatPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public virtual double? DoublePrice { get; set; }

        public string Str { get; set; }
        // public TestDecimalModel2 Price2 { get; set; }
    }

    public class TestDecimalModel2
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Price { get; set; }
    }
}
