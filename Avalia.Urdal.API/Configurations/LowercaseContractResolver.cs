using Newtonsoft.Json.Serialization;

namespace Avalia.Urdal.API.Configurations
{
    public class LowercaseContractResolver : DefaultContractResolver
    {
        protected override string ResolvePropertyName(string propertyName)
        {
            return propertyName.ToLower();
        }
    }
}
