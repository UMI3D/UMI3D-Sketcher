using Intraverse.Common.Logging;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Controller
{
    [TestOf(typeof(ProxyRemoteGraphRunner))]
    public class Test_ProxyRemoteGraphRunner
    {
        private Mock<IGenericLogger> loggerMock;

        private Mock<IProxyConfiguration> proxyConfigurationMock;

        private ProxyRemoteGraphRunner graphRunner;

        private HttpListener listener = null;

        private List<RemoteVariableData> answerOutputs;

        [SetUp]
        public void Setup()
        {
            this.loggerMock = new Mock<IGenericLogger>();
            this.proxyConfigurationMock = new Mock<IProxyConfiguration>();

            this.graphRunner = new(this.loggerMock.Object, this.proxyConfigurationMock.Object);

            this.answerOutputs = new List<RemoteVariableData>()
                {
                    new() { id = "1", value = "42" },
                    new() { id = "2", value = "Hello World" }
                };

            this.proxySuccess = true;
        }

        private const string PROXY_URL = "http://localhost:8080/";
        private bool proxySuccess = true;

        private Thread serverThread;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            this.listener = new HttpListener();
            this.listener.Prefixes.Add(PROXY_URL);
            this.listener.Start();

            this.serverThread = new Thread(() =>
            {
                try
                {
                    while (true)
                    {
                        HttpListenerContext context = this.listener.GetContext();
                        HttpListenerRequest request = context.Request;
                        HttpListenerResponse response = context.Response;

                        response.StatusCode = this.proxySuccess ? (int)HttpStatusCode.OK : (int)HttpStatusCode.InternalServerError;

                        if (request.HttpMethod == "POST" &&
                            request.Url.AbsolutePath.Equals(ProxyRemoteGraphRunner.EXECUTE_REMOTE_GRAPHS_WITH_FILE, StringComparison.OrdinalIgnoreCase))
                        {
                            byte[] buffer = Encoding.UTF8.GetBytes(Newtonsoft.Json.JsonConvert.SerializeObject(this.answerOutputs));
                            response.ContentType = "text/plain";
                            response.ContentLength64 = buffer.Length;
                            response.OutputStream.Write(buffer, 0, buffer.Length);
                        }

                        response.OutputStream.Close();
                    }
                }
                catch (ThreadAbortException)
                {
                    // Server stopped
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError("Mock proxy server error: " + e);
                }
            });

            this.serverThread.Start();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            this.serverThread.Abort();
            this.listener.Close();
        }

        [Test]
        public async Task ExecuteGraph_Valid()
        {
            // GIVEN
            RemoteGraphData data = new();
            this.proxyConfigurationMock.SetupGet(p => p.ProxyUrl).Returns(PROXY_URL);
            this.proxyConfigurationMock.SetupGet(p => p.ProxyToken).Returns("token");

            // WHEN
            RemoteGraphAnswer res = await this.graphRunner.ExecuteGraph(data);

            // THEN
            Assert.IsNotNull(res);
            Assert.AreEqual(2, res.Output.Count);
        }

        [Test]
        public void ExecuteGraph_ProxyUrlNotSet()
        {
            // GIVEN
            RemoteGraphData data = new();
            this.proxyConfigurationMock.SetupGet(p => p.ProxyUrl).Returns(string.Empty);

            // WHEN
            AsyncTestDelegate action = async () => await this.graphRunner.ExecuteGraph(data);

            // THEN
            Assert.ThrowsAsync<InvalidOperationException>(action);
        }

        [Test]
        public void ExecuteGraph_ProxyTokenNotSet()
        {
            // GIVEN
            RemoteGraphData data = new();
            this.proxyConfigurationMock.SetupGet(p => p.ProxyUrl).Returns(PROXY_URL);
            this.proxyConfigurationMock.SetupGet(p => p.ProxyToken).Returns(string.Empty);

            // WHEN
            AsyncTestDelegate action = async () => await this.graphRunner.ExecuteGraph(data);

            // THEN
            Assert.ThrowsAsync<InvalidOperationException>(action);
        }

        [Test]
        public async Task ExecuteGraph_ProxyError()
        {
            // GIVEN
            RemoteGraphData data = new();
            this.proxyConfigurationMock.SetupGet(p => p.ProxyUrl).Returns(PROXY_URL);
            this.proxyConfigurationMock.SetupGet(p => p.ProxyToken).Returns("token");
            this.proxySuccess = false;

            // WHEN
            RemoteGraphAnswer res = await this.graphRunner.ExecuteGraph(data);

            // THEN
            Assert.IsNull(res);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}