using com.inetum.agent.gpt;
using com.inetum.agent.knowledge;
using com.inetum.agent.utils.logging;
using com.inetum.networking.utils;
using Intraverse.GraphEditor.AI.RAG;
using Microsoft.Extensions.DependencyInjection;

using IAgentProxyConfig = com.inetum.agent.networking.proxy.IProxyConfiguration;
using IIntraverseProxyConfig = Intraverse.Common.Services.IProxyConfiguration;

namespace Intraverse.GraphEditor.AI
{
    /// <summary>
    /// Configuration class to run as the startup of the addon.
    /// </summary>
    public static class StartupAgentServices
    {
        public static void RegisterServices(ServiceCollection services)
        {
            services.AddSingleton<IGPTRequestService, GPTRequestService>();
            services.AddSingleton<ILogger, ConsoleLoggerService>();
            services.AddSingleton<IAgentProxyConfig>(provider => new IntraverseProxyConfiguration(provider.GetService<IIntraverseProxyConfig>()));
            services.AddSingleton<IHttpClientFactory, HttpClientFactory>();
            services.AddSingleton<ILLMEmbeddingService, LLMEmbeddingService>();
            services.AddSingleton<IRemoteKnowledgeBaseService, RemoteKnowledgeBaseService>();
        }
    }
}