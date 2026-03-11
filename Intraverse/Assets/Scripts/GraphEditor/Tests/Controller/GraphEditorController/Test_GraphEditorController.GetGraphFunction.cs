using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {

        [Test]
        public void GetFunction_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            GraphFunction localFunction = controller.CreateGraphFunction(graph.Id, new()
            {
                Name = "Local",
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);

            // WHEN
            GraphFunction function = controller.GetGraphFunction(graph.Id, localFunction.Id);

            // THEN
            Assert.IsNotNull(function);
            Assert.AreEqual(localFunction, function);
        }

        [Test]
        public void GetFunction_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            GraphFunction function = controller.GetGraphFunction(99, 99);

            // THEN
            Assert.IsNull(function);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}
