using com.inetum.agent.conversation;
using com.inetum.agent.gpt;
using com.inetum.networking.utils;

namespace com.inetum.agent
{
    public static class ServicesSetup
    {
        /// <summary>
        /// Setup the typically required services for the agent.
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <returns></returns>
        public static ServicesProvider RegisterServices(ServicesProvider serviceProvider)
        {
            if (!serviceProvider.IsServiceRegistered<IHttpClientFactory>())
                serviceProvider.RegisterService<IHttpClientFactory, HttpClientFactory>();
            if (!serviceProvider.IsServiceRegistered<IGPTRequestService>())
                serviceProvider.RegisterService<IGPTRequestService, GPTRequestService>();
            if (!serviceProvider.IsServiceRegistered<IGPTOpenAIDotNetRequestService>())
                serviceProvider.RegisterService<IGPTOpenAIDotNetRequestService, GPTRequestService>();
            if (!serviceProvider.IsServiceRegistered<ILLMEmbeddingService>())
                serviceProvider.RegisterService<ILLMEmbeddingService, LLMEmbeddingService>();
            if (!serviceProvider.IsServiceRegistered<IConversationService>())
                serviceProvider.RegisterService<IConversationService, ConversationService>();
            if (!serviceProvider.IsServiceRegistered<ISynthesisGenerationService>())
                serviceProvider.RegisterService<ISynthesisGenerationService, SynthesisGenerationService>();
            if (!serviceProvider.IsServiceRegistered<ITranscriptorFactory>())
                serviceProvider.RegisterService<ITranscriptorFactory, TranscriptorFactory>();

            return serviceProvider;
        }
    }
}

