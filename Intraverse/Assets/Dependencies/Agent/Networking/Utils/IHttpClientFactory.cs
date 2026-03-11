using System.Net.Http;

namespace com.inetum.networking.utils
{
    /// <summary>
    /// Factory interface for creating HttpClient instances.
    /// </summary>
    public interface IHttpClientFactory
    {
        public HttpClient CreateClient(string name);
    }
}