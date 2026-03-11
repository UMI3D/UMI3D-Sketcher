using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.inetum.agent.gpt
{
    /// <summary>
    /// Represents a conversation turnaking sequence between a user and an assistant, including optional tool calls and responses.
    /// </summary>
    /// <remarks>A <see cref="ChatExchange"/> encapsulates the messages exchanged during a single interaction,
    /// including the user's input, the assistant's response, any tool calls made by the assistant,  and the
    /// corresponding tool responses. It provides access to individual messages, the sequence  of all messages, and
    /// metadata about the exchange, such as whether it has ended.</remarks>
    public class ChatExchange
    {
        internal ChatExchange(GPTMessage userMessage)
        {
            UserMessage = userMessage;
        }

        public ChatExchange(GPTMessage userMessage, GPTMessage assistantMessage)
        {
            UserMessage = userMessage;
            AssistantMessage = assistantMessage;
        }

        public ChatExchange(GPTMessage userMessage, GPTMessage assistantMessage, IEnumerable<ToolCallSequence> toolCallSequences)
        {
            UserMessage = userMessage;
            AssistantMessage = assistantMessage;
            _assistantToolCallSequences = toolCallSequences?.ToList() ?? new();
        }

        /// <summary>
        /// Represents a sequence of tool calls made by an assistant and their corresponding responses.
        /// </summary>
        /// <remarks>This class encapsulates the messages exchanged between an assistant and tools during
        /// a specific interaction. It includes the message containing the tool calls initiated by the assistant and the
        /// responses received from the tools.</remarks>
        public class ToolCallSequence
        {
            public ToolCallSequence(GPTMessage assistantToolCallsMessage)
            {
                AssistantToolCallsMessage = assistantToolCallsMessage ?? throw new System.ArgumentNullException(nameof(assistantToolCallsMessage));
            }

            public ToolCallSequence(GPTMessage assistantToolCallsMessage, IEnumerable<GPTMessage> toolAnswersMessages) : this(assistantToolCallsMessage)
            {
                _toolAnswerMessages = toolAnswersMessages?.ToList() ?? new();
            }

            /// <summary>
            /// Gets or sets the message containing tool calls made by the assistant.
            /// </summary>
            /// Returns null if no tool calls were made.
            public GPTMessage AssistantToolCallsMessage { get; internal set; }

            public int ToolsToCallCount => AssistantToolCallsMessage.ToolCalls.Count;

            /// <summary>
            /// Gets or sets the array of messages containing responses from tools.
            /// </summary>
            public IReadOnlyList<GPTMessage> ToolAnswersMessages => _toolAnswerMessages;

            private readonly List<GPTMessage> _toolAnswerMessages = new();

            public void AddToolAnswerMessage(GPTMessage toolAnswerMessage)
            {
                if (toolAnswerMessage == null) throw new System.ArgumentNullException(nameof(toolAnswerMessage));
                if (toolAnswerMessage.Role is not GPTRole.Tool) throw new System.ArgumentException("GPTMessage is not a tool message", nameof(toolAnswerMessage));
                _toolAnswerMessages.Add(toolAnswerMessage);
            }

            public GPTMessage[] Messages
            {
                get
                {
                    List<GPTMessage> messages = new();

                    if (AssistantToolCallsMessage != null)
                        messages.Add(AssistantToolCallsMessage);
                    if (ToolAnswersMessages.Count > 0)
                        messages.AddRange(ToolAnswersMessages);

                    return messages.ToArray();
                }
            }
        }

        /// <summary>
        /// Gets or sets the user message in the chat exchange.
        /// </summary>
        public GPTMessage UserMessage { get; private set; }

        /// <summary>
        /// Gets or sets the assistant's response message in the chat exchange.
        /// </summary>
        public GPTMessage AssistantMessage { get; private set; }

        /// <summary>
        /// Set the assistant final message, marking the end of the exchange.
        /// </summary>
        /// <param name="assistantMessage"></param>
        public void SetAssistantFinalMessage(GPTMessage assistantMessage)
        {
            AssistantMessage = assistantMessage;
        }

        /// <summary>
        /// Gets or sets the message containing tool calls made by the assistant.
        /// </summary>
        /// Returns null if no tool calls were made.
        public IReadOnlyList<ToolCallSequence> AssistantToolCallSequences => _assistantToolCallSequences;

        private readonly List<ToolCallSequence> _assistantToolCallSequences = new();

        public void AddToolCallSequence(ToolCallSequence toolCallSequence)
        {
            if (toolCallSequence == null) throw new System.ArgumentNullException(nameof(toolCallSequence));
            _assistantToolCallSequences.Add(toolCallSequence);
        }

        /// <summary>
        /// Forget a toolcall sequence. Used for interruptions.
        /// </summary>
        public void RemoveAllToolCallSequences()
        {
            _assistantToolCallSequences.Clear();
        }

        /// <summary>
        /// Get a value indicating whether the chat exchange has ended.
        /// </summary>
        /// A chat exchange end when the assistant has provided a final response, after tool calls and their responses.
        public bool Ended => AssistantMessage != null;

        /// <summary>
        /// Gets the most recent message in the exchange.
        /// </summary>
        /// Order : assistant message, tool responses, tool call and user message.
        public GPTMessage LastMessage
        {
            get
            {
                if (AssistantMessage != null) return AssistantMessage;
                if (AssistantToolCallSequences.Count > 0)
                {
                    var lastSequence = AssistantToolCallSequences[^1];
                    if (lastSequence.ToolAnswersMessages.Count > 0) return lastSequence.ToolAnswersMessages[^1];
                    if (lastSequence.AssistantToolCallsMessage != null) return lastSequence.AssistantToolCallsMessage;
                }
                if (UserMessage != null) return UserMessage;
                return null;
            }
        }

        /// <summary>
        /// Provide an array with all messages of the exchange.
        /// </summary>
        public GPTMessage[] Messages
        {
            get
            {
                List<GPTMessage> messages = new();

                if (UserMessage != null)
                    messages.Add(UserMessage);

                if (AssistantToolCallSequences.Count > 0)
                {
                    foreach (var seq in AssistantToolCallSequences)
                        messages.AddRange(seq.Messages);
                }

                if (AssistantMessage != null)
                    messages.Add(AssistantMessage);

                return messages.ToArray();
            }
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new();

            foreach (var message in Messages)
            {
                if (message == null) continue;
                bool hasToolCalls = message.ToolCalls != null && message.ToolCalls.Count > 0;
                if (hasToolCalls)
                    stringBuilder.AppendLine($"# {message.Role} (Tool calls):\n{(string.IsNullOrEmpty(message?.Content) ? "<Empty message>" : message)}\n{message.ToolCalls.Aggregate("", (x, y) => x + $"- {y.Function.Name}({y.Function.Arguments})")}\n");
                else
                    stringBuilder.AppendLine($"# {message.Role}:\n{message}\n");
            }

            return stringBuilder.ToString();
        }
    }
}