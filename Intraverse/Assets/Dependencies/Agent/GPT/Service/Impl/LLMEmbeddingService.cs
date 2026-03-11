using com.inetum.agent.networking.proxy;
using com.inetum.agent.utils.logging;
using com.inetum.networking.utils;

using Newtonsoft.Json;

using OpenAI.Embeddings;

using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace com.inetum.agent.gpt
{
    [Singleton]
    public class LLMEmbeddingService : ILLMEmbeddingService
    {
        #region Dependencies

        private readonly IHttpClientFactory httpClientFactory;
        private readonly IProxyConfiguration proxyConfiguration;
        private readonly ILogger logger;

        public LLMEmbeddingService(IHttpClientFactory httpClientFactory, IProxyConfiguration proxyConfiguration, ILogger logger) : base()
        {
            this.httpClientFactory = httpClientFactory;
            this.proxyConfiguration = proxyConfiguration;
            this.logger = logger;
        }

        #endregion Dependencies

        private HttpClient httpClient;

        public async Task<double[]> CreateVectorEmbedding(string text, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException(nameof(text) + " cannot be null or empty.");

            string encodedText = Uri.EscapeDataString(text);

            string url = System.IO.Path.Join(proxyConfiguration.ProxyUrl, ProxyParametersConsts.PROXY_ENDPOINT_LLM_EMBEDDING);
            HttpRequestMessage request = new(HttpMethod.Post, url)
            {
                Headers = { { "Authorization", "Bearer " + proxyConfiguration.ProxyToken } },
                Content = new StringContent(JsonConvert.SerializeObject(new EmbeddingRequest() { Text = encodedText }), Encoding.UTF8, "application/json")
            };

            httpClient ??= httpClientFactory.CreateClient(string.Empty);
            HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);

            string respNotParsed = await response.Content.ReadAsStringAsync();

            try
            {
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                string errorString = $"[LLMEmbedding] Request failed. Cause: {response.StatusCode}. Content : {respNotParsed}";
                logger.LogError(errorString);
                throw new LLMException(errorString, e);
            }

            // Parse answer
            EmbeddingsResponse result = JsonConvert.DeserializeObject<EmbeddingsResponse>(respNotParsed);

            if (result.Data.Count == 0 || result.Data[0].Embedding == null)
                throw new LLMException($"[LLMEmbedding] Unexpected failure. No embedding sent.");

            return result.Data[0].Embedding.ToArray();
        }

        private class EmbeddingRequest
        {
            [JsonProperty("text")]
            public string Text { get; set; }
        }
    }
}