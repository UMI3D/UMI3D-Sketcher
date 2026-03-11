namespace com.inetum.agent.networking.proxy
{
    public interface IProxyConfiguration
    {
        /// <summary>
        /// Authentication token for the proxy server.
        /// </summary>
        string ProxyToken { get; }

        /// <summary>
        /// URL of the proxy server.
        /// </summary>
        string ProxyUrl { get; }
    }
}