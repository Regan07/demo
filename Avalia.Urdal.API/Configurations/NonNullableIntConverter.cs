using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace Avalia.Urdal.API.Configurations
{
    public class NonNullableIntConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(int);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            if (token.Type == JTokenType.Null)
            {
                return 0; // Set default value to 0 when JSON value is null
            }
            if (token.Type == JTokenType.Integer)
            {
                return token.Value<int>(); // Deserialize integer value
            }
            throw new JsonSerializationException($"Unexpected token type: {token.Type}");
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }

    public class StrictDecimalConverter : JsonConverter<decimal>
    {
        public override decimal ReadJson(JsonReader reader, Type objectType, decimal existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            try
            {
                if(reader.Value != null)
                {
                    if(reader.Value.ToString().Contains(","))
                    {
                        throw new Exception("Invalid decimal format.");
                    }
                }
                // Attempt to parse the value as a decimal
                return Convert.ToDecimal(reader.Value, CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                // Throw an exception if parsing fails
                throw new JsonSerializationException($"Error parsing decimal value of property '{reader.Path}'", ex);
            }
        }

        public override void WriteJson(JsonWriter writer, decimal value, JsonSerializer serializer)
        {
            // Write the decimal value as a string to ensure consistent formatting
            serializer.Serialize(writer, value.ToString());
        }
    }

}
