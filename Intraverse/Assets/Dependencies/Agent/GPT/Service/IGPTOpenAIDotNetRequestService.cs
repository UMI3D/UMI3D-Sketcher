using OpenAI;
using OpenAI.Chat;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.gpt
{
    // split to avoid exposing OpenAI types in public interface
    public interface IGPTOpenAIDotNetRequestService : IGPTRequestService
    {
        /// <summary>
        /// Request the generation of a response from the GPT service based on the current conversation context.
        /// </summary>
        /// Having complete message is used for function calling.
        /// <param name="gptContext"></param>
        /// <param name="parameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<Message> RequestMessageAsync(GPTContext gptContext,
            string instruction,
            RequestParameters parameters = default,
            CancellationToken cancellationToken = default);

        public Task<Message> RequestMessageFromToolCallsAsync(GPTContext gptContext,
            IEnumerable<(ToolCall toolCall, string result)> toolCalls,
            RequestParameters parameters = default,
            CancellationToken cancellationToken = default);
    }
}