using OpenAI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace com.inetum.agent.gpt
{
    public static class OpenAiDotNetExtensions
    {
        /// <summary>
        /// Converts a <see cref="Role"/> enumeration value to its corresponding <see cref="GPTRole"/> enumeration
        /// value.
        /// </summary>
        /// <param name="role">The <see cref="Role"/> value to convert.</param>
        /// <returns>The corresponding <see cref="GPTRole"/> value. If the <paramref name="role"/> is not recognized, <see
        /// cref="GPTRole.Assistant"/> is returned as the default.</returns>
        public static GPTRole ToGPTRole(this Role role)
        {
            return role switch
            {
                Role.System => GPTRole.System,
                Role.User => GPTRole.User,
                Role.Developer => GPTRole.Developer,
                Role.Assistant => GPTRole.Assistant,
                Role.Function => GPTRole.Function,
                Role.Tool => GPTRole.Tool,
                _ => GPTRole.Assistant,
            };
        }

        /// <summary>
        /// Converts a <see cref="GPTRole"/> value to its corresponding <see cref="Role"/> value.
        /// </summary>
        /// <param name="role">The <see cref="GPTRole"/> value to convert.</param>
        /// <returns>The equivalent <see cref="Role"/> value.</returns>
        /// <exception cref="System.NotImplementedException">Thrown if the provided <paramref name="role"/> value does not have a corresponding <see cref="Role"/>
        /// mapping.</exception>
        public static Role ToOpenAiDotNetRole(this GPTRole role)
        {
            return role switch
            {
                GPTRole.System => Role.System,
                GPTRole.Developer => Role.Developer,
                GPTRole.Assistant => Role.Assistant,
                GPTRole.User => Role.User,
                GPTRole.Function => Role.Function,
                GPTRole.Tool => Role.Tool,
                _ => throw new System.NotImplementedException(),
            };
        }

        /// <summary>
        /// Converts an <see cref="OpenAI.Chat.Message"/> instance to a <see cref="GPTMessage"/> instance.
        /// </summary>
        /// <remarks>This method maps the properties of an <see cref="OpenAI.Chat.Message"/> to their
        /// corresponding properties in a <see cref="GPTMessage"/>. If the <paramref name="message"/> contains tool
        /// calls, they are converted to a list of <see cref="GPTToolCall"/> instances. If no tool calls are present, an
        /// empty list is assigned to the <see cref="GPTMessage.ToolCalls"/> property.</remarks>
        /// <param name="message">The <see cref="OpenAI.Chat.Message"/> to convert. Cannot be <see langword="null"/>.</param>
        /// <returns>A <see cref="GPTMessage"/> instance representing the converted message.</returns>
        public static GPTMessage ToGPTMessage(this OpenAI.Chat.Message message)
        {
            GPTMessage gptMessage = new()
            {
                Role = message.Role.ToGPTRole(),
                Content = message.Content?.ToString() ?? string.Empty,
                Name = message.Name,
                ToolCallId = message.ToolCallId,
                ToolCalls = message.ToolCalls?.Select(tc => tc.ToGPTToolCall()).ToList() ?? new System.Collections.Generic.List<GPTToolCall>()
            };
            return gptMessage;
        }

        /// <summary>
        /// Converts an <see cref="OpenAI.Chat.Message"/> instance to a <see cref="GPTMessage"/> instance.
        /// </summary>
        /// <remarks>This method maps the properties of an <see cref="OpenAI.Chat.Message"/> to their
        /// corresponding properties in a <see cref="GPTMessage"/>. If the <paramref name="message"/> contains tool
        /// calls, they are converted to a list of <see cref="GPTToolCall"/> instances. If no tool calls are present, an
        /// empty list is assigned to the <see cref="GPTMessage.ToolCalls"/> property.</remarks>
        /// <param name="message">The <see cref="OpenAI.Chat.Message"/> to convert. Cannot be <see langword="null"/>.</param>
        /// <returns>A <see cref="GPTMessage"/> instance representing the converted message.</returns>
        public static GPTMessage ToGPTMessage(this OpenAI.Chat.Message message, ToolCall toolCall)
        {
            GPTMessage gptMessage = new()
            {
                Role = message.Role.ToGPTRole(),
                Content = message.Content?.ToString() ?? string.Empty,
                Name = message.Name,
                ToolCallId = toolCall.CallId,
                ToolCallName = toolCall.Name,
                ToolCalls = message.ToolCalls?.Select(tc => tc.ToGPTToolCall()).ToList() ?? new System.Collections.Generic.List<GPTToolCall>()
            };
            return gptMessage;
        }

        private static readonly Type messageType = typeof(OpenAI.Chat.Message);
        private static readonly PropertyInfo propertyInfo = messageType.GetProperty("ToolCalls", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        /// <summary>
        /// Converts a <see cref="GPTMessage"/> instance to an <see cref="OpenAI.Chat.Message"/> instance.
        /// </summary>
        /// Warning : This method does not handle tool calls; additional implementation may be required if tool calls are needed.
        /// <param name="gptMessage">The <see cref="GPTMessage"/> to convert. Must not be <c>null</c>.</param>
        /// <returns>An <see cref="OpenAI.Chat.Message"/> representing the converted <paramref name="gptMessage"/>.</returns>
        public static OpenAI.Chat.Message ToOpenAiDotNetMessage(this GPTMessage gptMessage)
        {
            if (gptMessage == null)
                throw new ArgumentNullException(nameof(gptMessage));

            if (gptMessage.ToolCallId != null)
            {
                ToolCall toolCall = new(gptMessage.ToolCallId, gptMessage.ToolCallName);
                return new OpenAI.Chat.Message(toolCall, gptMessage.Content);
            }
            else if (gptMessage.ToolCalls.Count > 0)
            {
                IReadOnlyList<ToolCall> toolCalls = gptMessage.ToolCalls.Select(tc => tc.ToOpenAiDotNetToolCall()).ToList().AsReadOnly();
                OpenAI.Chat.Message message = new(Role.Assistant, gptMessage.Content);

                // Use reflection to set the private ToolCalls property, this is a workaround as the OpenAI SDK does not provide a public constructor for this
                propertyInfo.SetValue(message, toolCalls);
                return message;
            }

            return new OpenAI.Chat.Message(gptMessage.Role.ToOpenAiDotNetRole(), gptMessage.Content, gptMessage.Name);
        }

        public static OpenAI.Tool ToOpenAiDotNetFunction(this GPTTool gptTool)
        {
            Function function = new(gptTool.Name, gptTool.Description, gptTool.Parameters);
            return new OpenAI.Tool(function);
        }

        public static GPTTool ToGPTTool(this OpenAI.Tool openAiTool)
        {
            return new GPTTool(openAiTool.Function.Name, openAiTool.Function.Description, openAiTool.Function.Arguments);
        }

        public static OpenAI.ToolCall ToOpenAiDotNetToolCall(this GPTToolCall gptToolCall)
        {
            return new OpenAI.ToolCall(gptToolCall.Id, gptToolCall.Name, gptToolCall.Arguments);
        }

        public static GPTToolCall ToGPTToolCall(this OpenAI.ToolCall openAiToolCall)
        {
            return new GPTToolCall
            {
                Id = openAiToolCall.Id,
                Name = openAiToolCall.Function.Name,
                Arguments = openAiToolCall.Function.Arguments.ToString()
            };
        }

        public static GPTTextResponseFormat ToGPTTextResponseFormat(this OpenAI.TextResponseFormat format)
        {
            return format switch
            {
                OpenAI.TextResponseFormat.Text => GPTTextResponseFormat.Text,
                OpenAI.TextResponseFormat.Json => GPTTextResponseFormat.Json,
                OpenAI.TextResponseFormat.JsonSchema => GPTTextResponseFormat.JsonSchema,
                OpenAI.TextResponseFormat.Auto => GPTTextResponseFormat.Auto,
                _ => GPTTextResponseFormat.Text,
            };
        }

        public static OpenAI.TextResponseFormat ToOpenAiDotNetTextResponseFormat(this GPTTextResponseFormat format)
        {
            return format switch
            {
                GPTTextResponseFormat.Text => OpenAI.TextResponseFormat.Text,
                GPTTextResponseFormat.Json => OpenAI.TextResponseFormat.Json,
                GPTTextResponseFormat.JsonSchema => OpenAI.TextResponseFormat.JsonSchema,
                GPTTextResponseFormat.Auto => OpenAI.TextResponseFormat.Auto,
                _ => OpenAI.TextResponseFormat.Text,
            };
        }
    }
}