namespace Intraverse.Common.Services
{
    public interface IProxyConfiguration
    {
        string ProxyUrl { get; }
        string ProxyToken { get; }
    }
}