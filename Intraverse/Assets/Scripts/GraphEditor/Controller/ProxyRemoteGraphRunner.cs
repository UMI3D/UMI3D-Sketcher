using Intraverse.Common.Logging;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller
{
    public class ProxyRemoteGraphRunner : IRemoteGraphRunner
    {
        private readonly IGenericLogger logger;

        private readonly IProxyConfiguration proxyConfiguration;

        private readonly HttpMessageHandler httpMessageHandler;

        public const string EXECUTE_REMOTE_GRAPHS = "/api/IntraverseGraphProxy/executeGraph";
        public const string EXECUTE_REMOTE_GRAPHS_WITH_FILE = "/api/IntraverseGraphProxy/executeGraphWithFile";

        public ProxyRemoteGraphRunner(IGenericLogger logger, IProxyConfiguration proxyConfiguration)
        {
            this.logger = logger;
            this.proxyConfiguration = proxyConfiguration;
        }

        public async Task<RemoteGraphAnswer> ExecuteGraph(RemoteGraphData data, IEnumerable<(string, IFile)> files = null)
        {
            const string DATA_KEY = "inputs";
            if (string.IsNullOrEmpty(this.proxyConfiguration.ProxyUrl))
            {
                throw new InvalidOperationException("Cannot execute remote graph: proxy url not set");
            }

            if (string.IsNullOrEmpty(this.proxyConfiguration.ProxyToken))
            {
                throw new InvalidOperationException("Cannot execute remote graph: not authenticated");
            }

            string url = this.proxyConfiguration.ProxyUrl;
            if (url.EndsWith("/"))
            {
                url = url[..^1];
            }

            url += EXECUTE_REMOTE_GRAPHS_WITH_FILE;

            using HttpClient httpClient = new();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", this.proxyConfiguration.ProxyToken);

            using MultipartFormDataContent form = new();

            // Add the serialized data as a JSON part
            string serializedData = JsonConvert.SerializeObject(data);

            StringContent jsonContent = new(serializedData, System.Text.Encoding.UTF8, "application/json");
            form.Add(jsonContent, DATA_KEY);

            // Add files if any
            if (files != null)
            {
                foreach ((string fileKey, IFile file) in files)
                {
                    using System.IO.Stream stream = file.OpenReadStream();
                    using StreamContent streamContent = new(stream);
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.MediaType ?? "application/octet-stream");
                    form.Add(streamContent, fileKey, file.FileName);
                }
            }

            HttpResponseMessage response = await httpClient.PostAsync(url, form);

            if (!response.IsSuccessStatusCode)
            {
                string errorText = await response.Content.ReadAsStringAsync();
                this.logger.LogError($"Networking error while executing remote graph: {response.ReasonPhrase} {errorText} {(int)response.StatusCode}");
                return null;
            }

            RemoteGraphAnswer answer = null;

            try
            {
                string responseText = await response.Content.ReadAsStringAsync();
                answer = new() { Output = JsonConvert.DeserializeObject<List<RemoteVariableData>>(responseText) };
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Deserialization error while executing remote graph: {ex.Message} ");
            }

            return answer;
        }
    }
}
