using com.inetum.agent.conversation;

using Newtonsoft.Json;

namespace com.inetum.agent.persona
{
    /// <summary>
    /// Helper class to build prompts.
    /// </summary>
    public class PromptBuilder : IPromptBuilder
    {
        private string systemMessageTemplate;

        public string SystemMessageTemplate { get => systemMessageTemplate; set => systemMessageTemplate = value; }

        private const string IDENTITY_TEMPLATE_KEY = "{{{identity}}}";
        private const string BEHAVIOUR_TEMPLATE_KEY = "{{{behaviour}}}";
        private const string SITUATION_TEMPLATE_KEY = "{{{situation}}}";
        private const string EMOTIONS_TEMPLATE_KEY = "{{{emotions}}}";
        private const string TONE_TEMPLATE_KEY = "{{{tone}}}";

        public PromptBuilder(string systemMessageTemplate)
        {
            if (!systemMessageTemplate.Contains(IDENTITY_TEMPLATE_KEY)
                || !systemMessageTemplate.Contains(BEHAVIOUR_TEMPLATE_KEY)
                || !systemMessageTemplate.Contains(SITUATION_TEMPLATE_KEY)
                || !systemMessageTemplate.Contains(EMOTIONS_TEMPLATE_KEY))
                throw new System.ArgumentException("Invalid template for system prompt");

            this.systemMessageTemplate = systemMessageTemplate;
        }

        private string InjectPromptBlock(string key, string prompt, string intro, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return prompt.Replace(key, "");
            else
                return prompt.Replace(key, intro + content);
        }

        public string GetSystemPrompt(IPersona persona, IPromptBuilder.PromptBuildingParameters parameters = default)
        {
            string prompt = SystemMessageTemplate;
            prompt = InjectPromptBlock(IDENTITY_TEMPLATE_KEY, prompt, "### Identity:\nThe controlled character is: ", persona.Description);
            prompt = InjectPromptBlock(BEHAVIOUR_TEMPLATE_KEY, prompt, "### Behaviour:\nThe character should behave this way:", persona.Behaviour);
            prompt = InjectPromptBlock(SITUATION_TEMPLATE_KEY, prompt, "### Situation:\nThe context of the conversation with the character is:", persona.Situation);

            const string DEFAULT_TONE_LIST = "[ assistant ]";
            string tone;
            if (parameters.AvailableToneStyles != null && parameters.AvailableToneStyles.Length > 0)
                tone = "[ " + string.Join(", ", parameters.AvailableToneStyles) + " ]";
            else
                tone = DEFAULT_TONE_LIST;

            prompt = InjectPromptBlock(TONE_TEMPLATE_KEY, prompt, string.Empty, tone);

            string emotions = "[ " + string.Join(", ", persona.Emotions) + " ]";
            prompt = InjectPromptBlock(EMOTIONS_TEMPLATE_KEY, prompt, "", emotions);

            return prompt;
        }

        public GeneratedAgentAnswer ParseAnswer(string text)
        {
            using System.IO.StringReader stringReader = new(text);
            using JsonTextReader jsonReader = new(stringReader);

            jsonReader.SupportMultipleContent = true;

            var serializer = JsonSerializer.Create(jsonDeserializationSettings);

            if (jsonReader.Read()) // Read the first JSON object, but not hallucinated subsequent ones that may be present with tool calling
            {
                return serializer.Deserialize<GeneratedAgentAnswer>(jsonReader);
            }
            else
            {
                throw new JsonSerializationException("No JSON content found in the provided text.");
            }
        }

        private static readonly JsonSerializerSettings jsonDeserializationSettings = new()
        {
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
        };
    }
}