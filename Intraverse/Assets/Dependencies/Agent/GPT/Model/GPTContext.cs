using com.inetum.agent.actions;
using com.inetum.agent.utils.logging;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace com.inetum.agent.gpt
{
    /// <summary>
    /// A web request to perform a gpt request whit history
    /// </summary>
    public class GPTContext
    {
        #region Fields

        /// <summary>
        /// Expected format of the GPT Request
        /// </summary>
        public GPTTextResponseFormat ResponseFormat { get; private set; }

        /// <summary>
        /// System used fro the GPT Request
        /// </summary>
        public string SystemMessageContent
        {
            get => this.systemMessageContent;
            set
            {
                if (this.systemMessageContent == value) return;

                this.systemMessageContent = value;
                this.systemMessage = new GPTMessage(GPTRole.System, this.systemMessageContent);
            }
        }

        /// <summary>
        /// Maximum number of exchanges of messages kept to perform the next request. Modifying this value update the current history.
        /// </summary>
        /// An exchange is a message from the user and a message from the assistant.
        public int HistoryMaxSize
        {
            get => this.historyMaxSize;
            set
            {
                value = System.Math.Clamp(value, 1, int.MaxValue);

                if (this.historyMaxSize == value) return;

                this.historyMaxSize = value;

                UpdateHistorySize();
            }
        }

        private int historyMaxSize = 5;

        private string systemMessageContent = string.Empty;

        private GPTMessage systemMessage;
        public GPTMessage SystemMessage => this.systemMessage;

        private readonly List<ChatExchange> history = new();

        /// <summary>
        /// Get all messages in the history, except the system message.
        /// </summary>
        public IReadOnlyList<GPTMessage> History => this.history.SelectMany(x => x.Messages).ToArray();

        /// <summary>
        /// Get all exchanges in the history.
        /// </summary>
        public IReadOnlyList<ChatExchange> ExchangesHistory => this.history;

        public ChatExchange LastExchange => this.history.Count > 0 ? this.history[^1] : throw new System.InvalidOperationException("No messages in context");

        public GPTMessage LastMessage => this.LastExchange.LastMessage;

        public IReadOnlyList<GPTTool> AvailableActions => this.availableActions.Values.ToList();

        private readonly Dictionary<string, GPTTool> availableActions = new();

        private readonly ILogger logger;

        public bool IsInToolSequence
        {
            get
            {
                if (this.history.Count == 0) return false;
                if (this.LastExchange.AssistantToolCallSequences.Count == 0) return false;
                ChatExchange.ToolCallSequence lasToolSequence = this.LastExchange.AssistantToolCallSequences[^1];
                return lasToolSequence.ToolsToCallCount > lasToolSequence.ToolAnswersMessages.Count;
            }
        }

        #endregion Fields

        /// <summary>
        /// Creates a GPT request from a prompt message (and potentially an history of previous messages)
        /// </summary>
        /// <param name="messages"></param>
        public GPTContext(string systemMessage, ILogger logger, GPTTextResponseFormat format = GPTTextResponseFormat.Text)
        {
            this.SystemMessageContent = systemMessage;
            this.ResponseFormat = format;
            this.logger = logger;
        }

        /// <summary>
        /// Get all messages in the history, including the system message.
        /// </summary>
        public IReadOnlyList<GPTMessage> GetAllMessages(bool ignoreTools = false, bool ignoreUnendedExchanges = false)
        {
            List<GPTMessage> allMessages = new();

            if (this.SystemMessage is not null)
                allMessages.Add(this.SystemMessage);

            IEnumerable<ChatExchange> historyExchanges = this.history;

            if (ignoreUnendedExchanges)
                historyExchanges = historyExchanges.Where(exchange => exchange.Ended);

            IEnumerable<GPTMessage> historyMessages = historyExchanges.SelectMany(exchange =>
            {
                if (ignoreTools)
                    return exchange.Messages.Where(m => m.Role is not GPTRole.Tool and not GPTRole.Function && m.ToolCalls.Count == 0);
                else
                    return exchange.Messages;
            });

            allMessages.AddRange(historyMessages);
            
            return allMessages;
        }

        /// <summary>
        /// Clear current message history.
        /// </summary>
        public void ClearHistory() => this.history.Clear();

        public void AddToHistory(IEnumerable<GPTMessage> messages)
        {
            if (messages == null || messages.Count() == 0)
                throw new System.ArgumentException("Messages cannot be null or empty.", nameof(messages));

            foreach (GPTMessage message in messages)
            {
                AddToHistory(message);
            }
        }

        public void AddToHistory(GPTMessage message)
        {
            switch (message.Role)
            {
                case GPTRole.User:
                    {
                        if (this.IsInToolSequence)
                            throw new System.InvalidOperationException("Cannot add an user message while in a tool call sequence. Complete the tool call sequence first.");

                        this.history.Add(new ChatExchange(message));
                        break;
                    }

                case GPTRole.Assistant:
                    {
                        if (this.IsInToolSequence)
                            throw new System.InvalidOperationException("Cannot add an assistant message while in a tool call sequence. Complete the tool call sequence first.");

                        if (message.ToolCalls != null && message.ToolCalls.Count > 0)
                        {
                            ChatExchange.ToolCallSequence newToolCallSequence = new(message);
                            this.LastExchange.AddToolCallSequence(newToolCallSequence);
                            this.logger.Log($"[GPTContext] New tool call sequence started with {message.ToolCalls.Count} tool calls.");
                        }
                        else if (this.history.Count > 0 && this.LastExchange.AssistantMessage is null)
                        {
                            this.LastExchange.SetAssistantFinalMessage(message); // final assistant message
                        }
                        else if (this.history.Count == 0 || this.LastExchange.AssistantMessage is not null)
                        {
                            this.history.Add(new ChatExchange(null, message)); // edge case: first message is assistant message without user message or new exchange with only assistant message
                        }

                        break;
                    }

                case GPTRole.Tool:
                    {
                        if (this.history.Count == 0) throw new System.InvalidOperationException("No user message found in history to associate with the assistant message.");

                        if (this.LastExchange.AssistantToolCallSequences.Count == 0) throw new System.InvalidOperationException("No assistant message found in history to associate with the tool message.");

                        if (!this.IsInToolSequence) throw new System.InvalidOperationException("No pending tool call found in history to associate with the tool message.");

                        ChatExchange.ToolCallSequence lastToolSequence = this.LastExchange.AssistantToolCallSequences[^1];
                        lastToolSequence.AddToolAnswerMessage(message);
                        break;
                    }

                case GPTRole.System:
                    throw new System.InvalidOperationException("System messages should not be added to the history. They are used to set the context for the conversation.");

                case GPTRole.Developer:
                    throw new System.InvalidOperationException("Developer messages should not be added to the history. They are used for internal purposes.");

                default:
                    throw new System.ArgumentException($"Unknown message role: {message.Role}");
            }

            UpdateHistorySize();
        }

        public void AddToHistory(ChatExchange exchange)
        {
            if (exchange == null)
                throw new System.ArgumentNullException(nameof(exchange), "Exchange cannot be null.");

            this.history.Add(exchange);
            UpdateHistorySize();
        }

        public void RemoveLastExchange()
        {
            this.history.RemoveAt(this.history.Count - 1);
        }

        private void UpdateHistorySize()
        {
            bool isHistoryTooBig = this.historyMaxSize < this.history.Count;
            if (isHistoryTooBig)
            {
                this.history.RemoveRange(0, this.history.Count - this.historyMaxSize);
            }
        }

        public static string FormatActionName(string input)
        {
            if (Regex.IsMatch(input, "^[a-zA-Z0-9_-]{1,64}$"))
                return input;

            string cleanedInput = Regex.Replace(ToPascalCase(input), @"[^a-zA-Z0-9\\s]", string.Empty); //remove special characters

            static string ToPascalCase(string str)
            {
                return Regex.Replace(str, @"\b[a-z]", m => m.Value.ToUpper());
            }

            return cleanedInput.Length > 64 ? cleanedInput[..64] : cleanedInput;
        }

        public void AddAvailableAction(string actionName, string actionDescription)
            => AddAvailableAction(actionName, actionDescription, null);

        public void AddAvailableAction(string actionName, string actionDescription, IEnumerable<AgentActionParameter> parameters)
        {
            if (string.IsNullOrWhiteSpace(actionName))
                throw new System.ArgumentException("Action name is null or empty.");

            if (string.IsNullOrWhiteSpace(actionDescription))
                throw new System.ArgumentException("Action description is null or empty.");

            string formattedActionName = FormatActionName(actionName);

            if (this.availableActions.ContainsKey(actionName))
                throw new System.InvalidOperationException("An action with the same name is already registered. Please chose another name.");

            GPTTool tool = new(formattedActionName, actionDescription, parameters);

            this.availableActions.Add(tool.Name, tool);
        }

        public void RemoveAvailableAction(string actionName)
        {
            if (string.IsNullOrWhiteSpace(actionName))
                throw new System.ArgumentException("Action name cannot be null or empty.", nameof(actionName));

            string formattedActionName = FormatActionName(actionName);

            if (!this.availableActions.ContainsKey(formattedActionName))
            {
                this.logger.LogWarning($"No action with name {formattedActionName} found. Action will not be removed from the history.");
                return;
            }

            this.availableActions.Remove(formattedActionName);
        }

        public override string ToString()
        {
            StringBuilder sb = new();
            sb.AppendLine("GPTContext:");
            sb.AppendLine($"  ResponseFormat: {this.ResponseFormat}");
            sb.AppendLine($"  HistoryMaxSize: {this.HistoryMaxSize}");
            sb.AppendLine($"  SystemMessage:\n{this.SystemMessageContent}");
            sb.AppendLine($"  AvailableActions: ({this.AvailableActions.Count})");
            foreach (GPTTool action in this.AvailableActions)
            {
                sb.AppendLine($"    - {action.Function.Name} | {action.Function.Description}");
            }

            sb.AppendLine($"  ExchangesHistory: ({this.ExchangesHistory.Count})");

            int i = 1;
            foreach (ChatExchange exchange in this.ExchangesHistory)
            {
                sb.AppendLine($"--- Exchange {i}\n" + exchange.ToString() + "\n");
                i++;
            }

            return sb.ToString();
        }
    }
}