using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation;
using Intraverse.GraphEditor.Implementation.Controller;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    public partial class Test_IntraverseGraphEditorController
    {
        [Test]
        public async Task UploadGraph_Valid()
        {
            // GIVEN
            IIntraverseGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object,
                this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(IntraverseGraphTypes.REMOTE_GRAPH_TYPE);

            // WHEN
            bool res = await controller.UploadRemoteGraph(graph.Id);

            // THEN
            Assert.IsTrue(res);
        }

        [Test]
        public async Task UploadGraph_ScriptingGraph()
        {
            // GIVEN
            IIntraverseGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object,
                this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            bool res = await controller.UploadRemoteGraph(graph.Id);

            // THEN
            Assert.IsFalse(res);
            this.logger.Verify(l => l.LogError(It.IsAny<string>(), true));
        }

        [Test]
        public async Task UploadGraph_NonExistingGraph()
        {
            // GIVEN
            IIntraverseGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object,
                this.serviceProviderMock.Object);

            // WHEN
            bool res = await controller.UploadRemoteGraph(99);

            // THEN
            Assert.IsFalse(res);
            this.logger.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        [Test]
        public async Task UploadGraph_NonRemoteGraph()
        {
            // GIVEN
            IIntraverseGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object,
                this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            bool res = await controller.UploadRemoteGraph(graph.Id);

            // THEN
            Assert.IsFalse(res);
            this.logger.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }
    }
}
