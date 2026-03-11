using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace com.inetum.agent.conversation
{
    public class FlexibleStringConverter : JsonConverter<string>
    {
        public override string ReadJson(JsonReader reader, Type objectType, string existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                return (string)reader.Value;
            }
            else if (reader.TokenType == JsonToken.StartArray) // Temporary fix: we should instead request a specific format from the LLM.
            {
                JArray array = JArray.Load(reader);
                return array.Count > 0 ? array[0].ToString() : string.Empty;
            }
            else if (reader.TokenType == JsonToken.Null)
            {
                return string.Empty;
            }

            throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing string.");
        }

        public override void WriteJson(JsonWriter writer, string value, JsonSerializer serializer)
        {
            writer.WriteValue(value);
        }
    }

    [System.Serializable]
    public class GeneratedAgentSentence
    {
        public string text = string.Empty;
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string emotion = string.Empty;
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string tone = string.Empty;
        public float toneDegree = 1f;
        public float addressingScore = 1f;
    }
}