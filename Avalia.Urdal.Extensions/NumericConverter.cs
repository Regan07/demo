using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Extensions
{
    public class NumericConverter<T> : JsonConverter<T>
    {
        public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            try
            {
                if (reader.Value != null)
                {
                    // Explicitly convert the value to a string using CultureInfo.InvariantCulture
                    string stringValue = Convert.ToString(reader.Value, CultureInfo.InvariantCulture);

                    if (stringValue.Contains(",") || string.IsNullOrWhiteSpace(stringValue))
                    {
                        throw new Exception($"Invalid {typeof(T).Name} format.");
                    }

                    // If the type is Nullable<T>, we need to get the underlying type (decimal in case of decimal?)
                    Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                    // Ensure that the conversion uses CultureInfo.InvariantCulture
                    return (T)Convert.ChangeType(stringValue, targetType, CultureInfo.InvariantCulture);
                }

                // Handle null values if necessary
                return default(T); // or throw an exception
            }
            catch (Exception ex)
            {
                // Throw an exception if parsing fails
                throw new JsonSerializationException($"Error parsing {typeof(T).Name} value of property '{reader.Path}'", ex);
            }
        }

        public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
        {
            // Use default serialization behavior
            serializer.Serialize(writer, value);
        }
    }
}
