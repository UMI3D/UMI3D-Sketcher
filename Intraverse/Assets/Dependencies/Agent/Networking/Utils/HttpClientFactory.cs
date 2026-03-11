using com.inetum.agent;

using System.Net.Http;

namespace com.inetum.networking.utils
{
    // see why factory here : https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-net-http-httpclient#instancing
    [Singleton]
    public class HttpClientFactory : IHttpClientFactory
    {
        /// <summary>
        /// Creates a new instance of HttpClient with the specified name.
        /// </summary>
        /// <param name="name">Logical name of the client to create.</param>
        /// <returns></returns>
        public HttpClient CreateClient(string name)
        {
            HttpClient clientInstance = new HttpClient();
            // TODO: need to implement a better factory or use Microsoft.Extensions.Https with Microsoft.Extensions.DependencyInjection
            // such a factory should avoid creating lots of clients, while managing the lifetime of each client and accept different headers

            return clientInstance;
        }
    }
}