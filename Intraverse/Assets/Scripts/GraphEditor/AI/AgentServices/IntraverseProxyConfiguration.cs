using IAgentProxyConfig = com.inetum.agent.networking.proxy.IProxyConfiguration;
using IIntraverseProxyConfig = Intraverse.Common.Services.IProxyConfiguration;

namespace Intraverse.GraphEditor.AI
{
    public class IntraverseProxyConfiguration : IAgentProxyConfig
    {
        private readonly IIntraverseProxyConfig proxyConfig;

        public IntraverseProxyConfiguration(IIntraverseProxyConfig proxyConfig)
        {
            this.proxyConfig = proxyConfig;
        }

        public string ProxyUrl => this.proxyConfig.ProxyUrl;

        public string ProxyToken => this.proxyConfig.ProxyToken;
    }
}