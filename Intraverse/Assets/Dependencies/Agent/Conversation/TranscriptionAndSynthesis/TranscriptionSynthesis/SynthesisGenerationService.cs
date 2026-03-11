using com.inetum.agent.gpt;
using com.inetum.agent.utils.logging;

using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.conversation
{
    [Singleton]
    public class SynthesisGenerationService : ISynthesisGenerationService
    {
        private readonly IGPTRequestService llmRequestService;
        private readonly ILogger logger;

        public const string DEFAULT_PROMPT = "You will receive a transcription of a conversation where one or several users speak. " +
            "Summarize the conversation in the form of a relevant synthesis. " +
            "Write this synthesis in the same language spoken by the users of the conversation.";

        public SynthesisGenerationService(IGPTRequestService llmRequestService, ILogger logger) : base()
        {
            this.llmRequestService = llmRequestService;
            this.logger = logger;
        }

        public async Task<string> RequestSynthesisAsync(string transcriptionText,
                                                        string synthesisPrompt,
                                                        string model = LLMNames.DEFAULT_LLM_MODEL,
                                                        CancellationToken cancellationToken = default)
        {
            if (transcriptionText == null) throw new System.ArgumentNullException(nameof(transcriptionText));
            if (synthesisPrompt == null) throw new System.ArgumentNullException(nameof(synthesisPrompt));

            GPTContext context = new GPTContext(synthesisPrompt, this.logger, GPTTextResponseFormat.Text);

            var requestParameters = new IGPTRequestService.RequestParameters()
            {
                Model = model
            };

            (bool success, string answser) = await llmRequestService.RequestAsync(context, transcriptionText, requestParameters, cancellationToken);

            if (success)
            {
                return answser;
            }
            else
            {
                logger.LogError("[SynthesisGenerationService] Failed to generate synthesis");
                return null;
            }
        }

        public async Task<string> RequestSynthesisAsync(string transcriptionText,
                                                        string model = LLMNames.DEFAULT_LLM_MODEL,
                                                        CancellationToken cancellationToken = default)
        {
            return await RequestSynthesisAsync(transcriptionText, DEFAULT_PROMPT, model, cancellationToken);
        }
    }
}