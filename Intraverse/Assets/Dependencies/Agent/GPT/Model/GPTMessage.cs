using com.inetum.agent.actions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent.gpt
{
    public class GPTMessage
    {
        public GPTRole Role { get; set; }

        public string Content { get; set; }

        public string Name { get; set; }

        public List<GPTToolCall> ToolCalls { get; set; } = new();

        public string ToolCallId { get; set; }
        public string ToolCallName { get; set; }

        public GPTMessage() { }

        public GPTMessage(GPTRole role, string content, string name = null)
        {
            this.Role = role;
            this.Content = content;
            this.Name = name;
        }
    }

    public enum GPTRole
    {
        System = 1,
        Developer,
        Assistant,
        User,
        Function,
        Tool
    }

    public class GPTToolCall
    {
        public string Id { get; set; }
        public GPTToolCall Function => this;
        public string Name { get; set; }
        public string Arguments { get; set; }
    }

    public class GPTTool
    {
        public GPTTool(string name, string description, IEnumerable<AgentActionParameter> agentActionParameters)
        {

            this.Name = name;
            this.Description = description;
            this.Parameters = ParameterBuilder.BuildParametersJson(agentActionParameters);
        }

#if NET_4_6 || NET_STANDARD_2_0
        public GPTTool(string name, string description, Newtonsoft.Json.Linq.JToken Parameters)
#else
        public GPTTool(string name, string description, System.Text.Json.Nodes.JsonNode? Parameters)
#endif
        {
            this.Name = name;
            this.Description = description;
            this.Parameters = Parameters;
        }

        public GPTTool Function => this;
        public string Name { get; set; }
        public string Description { get; set; }

#if NET_4_6 || NET_STANDARD_2_0
        public Newtonsoft.Json.Linq.JToken Parameters { get; set; } = null;
#else
        public System.Text.Json.Nodes.JsonNode? Parameters { get; set; } = null;
#endif

        public static class ParameterBuilder
        {
#if NET_4_6 || NET_STANDARD_2_0
            public static Newtonsoft.Json.Linq.JToken BuildParametersJson(IEnumerable<AgentActionParameter> parameters)
            {
                if (parameters == null)
                    return null;

                return Newtonsoft.Json.Linq.JToken.FromObject(
                    new
                    {
                        type = "object",
                        properties = parameters.ToDictionary(
                                    p => p.Name,
                                    p => new Dictionary<string, object>
                                    {
                                        { "type", MapTypeToJsonType(p.Type) }
                                    }
                                ),
                        required = parameters.Where(p => p.Required).Select(p => p.Name).ToArray()
                    });
            }
#else
            public static System.Text.Json.Nodes.JsonNode? BuildParametersJson(IEnumerable<AgentActionParameter> parameters)
            {
                if (parameters == null)
                    return null;

                var schema = new
                {
                    type = "object",
                    properties = parameters.ToDictionary(
                                    p => p.Name,
                                    p => new Dictionary<string, object>
                                    {
                                        { "type", MapTypeToJsonType(p.Type) }
                                    }
                                ),
                    required = parameters.Where(p => p.Required).Select(p => p.Name).ToArray()
                };

                string jsonString = System.Text.Json.JsonSerializer.Serialize(schema);

                // Parse the JSON string into a JsonNode
                System.Text.Json.Nodes.JsonNode? jsonNode = System.Text.Json.Nodes.JsonNode.Parse(jsonString);
                return jsonNode;
            }
#endif
            private static string MapTypeToJsonType(Type type)
            {
                if (type == typeof(string)) return "string";
                if (type == typeof(int) || type == typeof(long)) return "integer";
                if (type == typeof(float) || type == typeof(double) || type == typeof(decimal)) return "number";
                if (type == typeof(bool)) return "boolean";
                return "string"; // default fallback
            }
        }
    }

    public enum GPTTextResponseFormat
    {
        Auto,
        Text,
        [Obsolete]
        Json,
        JsonSchema
    }
}
