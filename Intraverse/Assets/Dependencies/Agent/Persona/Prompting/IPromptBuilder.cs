using com.inetum.agent.conversation;

namespace com.inetum.agent.persona
{
    /// <summary>
    /// Interface for building the system prompt for agents.
    /// Provides methods to generate system prompts based on persona and parameters,
    /// and to parse agent answers from text.
    /// </summary>
    public interface IPromptBuilder
    {
        /// <summary>
        /// Template string used for constructing the system message.
        /// </summary>
        string SystemMessageTemplate { get; set; }

        /// <summary>
        /// Generates a system prompt using the provided persona and optional parameters.
        /// </summary>
        /// <param name="persona">The persona representing the agent's identity and behavior.</param>
        /// <param name="parameters">Optional parameters for prompt building, such as available tone styles.</param>
        /// <returns>A formatted system prompt string.</returns>
        string GetSystemPrompt(IPersona persona, PromptBuildingParameters parameters = default);

        /// <summary>
        /// Parses the agent's answer from a given text string.
        /// </summary>
        /// <param name="text">The text to parse into a GeneratedAgentAnswer.</param>
        /// <returns>A GeneratedAgentAnswer object containing parsed sentences and metadata.</returns>
        GeneratedAgentAnswer ParseAnswer(string text);

        /// <summary>
        /// Parameters used for building prompts, such as available tone styles.
        /// </summary>
        public struct PromptBuildingParameters
        {
            /// <summary>
            /// Array of available tone styles for the agent's responses.
            /// </summary>
            public string[] AvailableToneStyles;
        }
    }
}