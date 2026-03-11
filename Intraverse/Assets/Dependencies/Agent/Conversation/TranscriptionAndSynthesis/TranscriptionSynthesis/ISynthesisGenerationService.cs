using com.inetum.agent.gpt;

using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.conversation
{
    public interface ISynthesisGenerationService
    {
        Task<string> RequestSynthesisAsync(string transcriptionText, string model = LLMNames.DEFAULT_LLM_MODEL, CancellationToken cancellationToken = default);

        Task<string> RequestSynthesisAsync(string transcriptionText, string synthesisPrompt, string model = LLMNames.DEFAULT_LLM_MODEL, CancellationToken cancellationToken = default);
    }
}