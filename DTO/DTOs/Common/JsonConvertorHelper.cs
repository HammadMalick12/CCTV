using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class JsonConvertorHelper : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(string);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString());
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // Check if the value is an integer or a string
            if (reader.TokenType == JsonToken.Integer)
            {
                return reader.Value.ToString();
            }

            // If the value is already a string, return as is
            if (reader.TokenType == JsonToken.String)
            {
                return reader.Value.ToString();
            }

            throw new JsonSerializationException("Unexpected token type for channelID.");
        }
    }
}
