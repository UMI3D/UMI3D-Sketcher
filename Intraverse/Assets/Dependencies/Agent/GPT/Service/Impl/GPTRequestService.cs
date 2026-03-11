using com.inetum.agent.networking.proxy;
using com.inetum.agent.utils.logging;
using com.inetum.networking.utils;

using Newtonsoft.Json;

using OpenAI;
using OpenAI.Chat;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
#if !(NET_UNITY_4_8 || UNITY_REFERENCES)
using System.Reflection;
#endif

namespace com.inetum.agent.gpt
{
    [Singleton]
    public class GPTRequestService : IGPTRequestService, IGPTOpenAIDotNetRequestService
    {
        private const string HEADER_MODEL_OPTION = "Model";
        private const string HEADER_AUTHORIZATION = "Authorization";

        #region Dependencies

        private readonly IHttpClientFactory httpClientFactory;
        private readonly IProxyConfiguration proxyConfiguration;
        private readonly ILogger logger;

        public GPTRequestService(IHttpClientFactory httpClientFactory, IProxyConfiguration proxyConfiguration, ILogger logger) : base()
        {
            this.httpClientFactory = httpClientFactory;
            this.proxyConfiguration = proxyConfiguration;
            this.logger = logger;
        }

        #endregion Dependencies

        public async Task<(bool success, string response)> RequestAsync(GPTContext gptContext,
            string instruction,
            IGPTRequestService.RequestParameters parameters = default,
            CancellationToken cancellationToken = default)
        {
            Message assistantResponseMessage = await RequestMessageAsync(gptContext, instruction, parameters, cancellationToken);

            return (success: true, assistantResponseMessage?.Content?.ToString() ?? string.Empty);
        }

        /// <summary>
        /// Performs a web request to gpt (via proxy) and returns result.
        /// Uses history if <paramref name="gptContext"/> history size is greater than 0.
        /// </summary>
        /// This won't update the gpt context history, use <see cref="RequestAsync"/> instead.
        /// <returns></returns>
        public Task<Message> RequestMessageAsync(GPTContext gptContext,
            string instruction,
            IGPTRequestService.RequestParameters parameters = default,
            CancellationToken cancellationToken = default)
        {
            if (instruction == null) throw new ArgumentNullException("Instruction cannot be null", nameof(instruction));

            if (string.IsNullOrWhiteSpace(instruction)) throw new ArgumentException("Instruction cannot empty", nameof(instruction));

            if (gptContext == null) throw new ArgumentNullException("GPT Context cannot be null", nameof(gptContext));

            Message userMessage = new(Role.User, instruction);

            if (gptContext.ExchangesHistory.Count > 0 && gptContext.LastExchange.AssistantMessage == null)
            {
                gptContext.RemoveLastExchange(); // remove the last exchange if it is not completed, ensure clean new exchange at the cost of the last user message
            }

            gptContext.AddToHistory(userMessage.ToGPTMessage());
            return RequestMessageAsync(gptContext, parameters, cancellationToken);
        }

        public Task<Message> RequestMessageFromToolCallsAsync(GPTContext gptContext,
            IEnumerable<(ToolCall toolCall, string result)> toolCalls,
            IGPTRequestService.RequestParameters parameters = default,
            CancellationToken cancellationToken = default)
        {
            if (toolCalls == null) throw new ArgumentNullException("Tool calls cannot be null", nameof(toolCalls));

            if (gptContext == null) throw new ArgumentNullException("GPT Context cannot be null", nameof(gptContext));

            gptContext.AddToHistory(toolCalls.Select(tc => new GPTMessage(GPTRole.Tool, tc.result) { ToolCallId = tc.toolCall.Id, ToolCallName = tc.toolCall.Name }));
            return RequestMessageAsync(gptContext, parameters, cancellationToken);
        }

        private async Task<Message> RequestMessageAsync(GPTContext gptContext,
            IGPTRequestService.RequestParameters parameters,
            CancellationToken cancellationToken = default)
        {
            if (gptContext == null) throw new ArgumentNullException(nameof(gptContext));

            if (string.IsNullOrEmpty(this.proxyConfiguration.ProxyUrl)) throw new InvalidOperationException($"[GPTService] GPT Request failed. Proxy url not set");

            ChatRequest chatRequest = BuildChatRequest(gptContext, parameters);

            // uncomment for easy gpt debugging
            // this.logger.Log($"[GPTService] Requesting GPT.\n" +
            //                    $"|| Model: {parameters.Model}\n" +
            //                    $"|| Instruction:{gptContext.LastExchange.Messages.Aggregate("\n", (x, y) => x + $"- {y.Content}\n")}" +
            //                    $"|| Context:\n{gptContext}");
            //this.logger.Log($"[GPTService] Requesting GPT.\n" +
            //                   $"|| Model: {parameters.Model}\n" +
            //                   $"|| Instruction:{gptContext.LastExchange.Messages.Aggregate("\n", (x, y) => x + $"- {y.Content}\n")}" +
            //                   $"|| Context:\n{gptContext}");

            try
            {
                // Ensure we always send a model header value
                string model = string.IsNullOrWhiteSpace(parameters.Model) ? LLMNames.DEFAULT_LLM_MODEL : parameters.Model;
                ChatResponse chatResponse = await Request(chatRequest, model, cancellationToken);
                Message assistantResponseMessage = chatResponse.FirstChoice.Message;
                gptContext.AddToHistory(assistantResponseMessage.ToGPTMessage());
                return assistantResponseMessage;
            }
            catch (Exception)
            {
                gptContext.RemoveLastExchange(); // remove the last exchange if the request failed
                throw;
            }
        }

        private ChatRequest BuildChatRequest(GPTContext gptContext, IGPTRequestService.RequestParameters parameters)
        {
            // Prepare truncated messages history
            ChatRequest chatRequest;
            List<Message> messages = gptContext.GetAllMessages().Select(x => x.ToOpenAiDotNetMessage()).ToList();
            if (gptContext.AvailableActions.Count > 0)
                chatRequest = new(messages, gptContext.AvailableActions.Select(a => a.ToOpenAiDotNetFunction()), responseFormat: gptContext.ResponseFormat.ToOpenAiDotNetTextResponseFormat());
            else // with no tools, requires a different constructor
                chatRequest = new(messages, responseFormat: gptContext.ResponseFormat.ToOpenAiDotNetTextResponseFormat());
            return chatRequest;
        }

        private async Task<ChatResponse> Request(ChatRequest chatRequest, string model, CancellationToken cancellationToken = default)
        {
            // 1. Create request
            using HttpClient client = this.httpClientFactory.CreateClient(name: string.Empty);
            client.DefaultRequestHeaders.Add(HEADER_AUTHORIZATION, "Bearer " + this.proxyConfiguration.ProxyToken);
            client.DefaultRequestHeaders.Add(HEADER_MODEL_OPTION, model);

            // 2. Send it
            using HttpResponseMessage response = await client.PostAsync(this.proxyConfiguration.ProxyUrl + ProxyParametersConsts.PROXY_ENDPOINT_LLM_COMPLETION,
                    new StringContent(chatRequest.ToString(), Encoding.UTF8, "application/json"),
                    cancellationToken);

            // 3. Parse it
            string responseNotParsed = await response.Content.ReadAsStringAsync();

            cancellationToken.ThrowIfCancellationRequested();

            if (!response.IsSuccessStatusCode)
            {
                string message = $"[GPTService] GPT Request failed. Status code {response.StatusCode}. Content : {responseNotParsed}";
                this.logger.LogError(message);

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest && responseNotParsed.Contains("The response was filtered due to the prompt"))
                    throw new ContentPolicyException();

                throw new LLMException(message);
            }

            this.logger.Log($"[GPTService] GPT Request succeeded. Response : {responseNotParsed}");

            // 3. Parse and deserialize it
            try
            {
#if NET_UNITY_4_8 || UNITY_REFERENCES
                ChatResponse chatResponse = JsonConvert.DeserializeObject<ChatResponse>(responseNotParsed);
#else
                ChatResponse chatResponse = System.Text.Json.JsonSerializer.Deserialize<ChatResponse>(responseNotParsed, GetJsonSerializationOptions());
#endif
                return chatResponse;
            }
            catch (Exception e)
            {
                this.logger.LogError("[GPTService] Unable to deserialize GPT message. Cause :\n" + e);
                throw;
            }
        }

#if !(NET_UNITY_4_8 || UNITY_REFERENCES)
        public static System.Text.Json.JsonSerializerOptions GetJsonSerializationOptions()
        {
            var type = typeof(OpenAIClient);
            var property = type.GetProperty("JsonSerializationOptions", BindingFlags.Static | BindingFlags.NonPublic);
            if (property == null)
                throw new InvalidOperationException("JsonSerializationOptions property not found.");

            var value = property.GetValue(null) as System.Text.Json.JsonSerializerOptions;
            if (value == null)
                throw new InvalidOperationException("JsonSerializationOptions value is null.");

            return value;
        }
#endif
    }
}