using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.gpt
{
    public interface IGPTRequestService
    {
        #region Data

        /// <summary>
        /// Parameters for <see cref="IGPTRequestService.RequestAsync(GPTContext, RequestParameters, CancellationToken)"/>
        /// </summary>
        public struct RequestParameters
        {
            /// <summary>
            /// Suggested LLM model to use
            /// </summary>
            public string Model;
        }

        #endregion Data

        /// <summary>
        /// Request the generation of a response from the GPT service based on the current conversation context.
        /// </summary>
        /// Directly get the content of the response as a string.
        /// <param name="gptContext"></param>
        /// <param name="parameters"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<(bool success, string response)> RequestAsync(GPTContext gptContext,
            string instruction,
            RequestParameters parameters = default,
            CancellationToken cancellationToken = default);
    }
}