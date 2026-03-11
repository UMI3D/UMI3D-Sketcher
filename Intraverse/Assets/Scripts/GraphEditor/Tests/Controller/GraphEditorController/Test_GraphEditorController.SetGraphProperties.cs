using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void SetGraphProperties_Valid_NewValues()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphModified = false;
            Graph modified = null;
            controller.OnGraphModified += (g) => { onGraphModified = true; modified = g; };
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            string newName = "New name";
            string newData = "New data";
            (Graph oldGraph, Graph newGraph) = controller.SetGraphProperties(new Graph()
            {
                Id = graph.Id,
                Name = newName,
                Data = newData
            });

            // THEN
            Assert.IsTrue(onGraphModified);
            Assert.AreEqual(graph, modified);

            Assert.AreEqual(newName, graph.Name);
            Assert.AreEqual(newName, newGraph.Name);

            Assert.AreEqual(newData, graph.Data);
            Assert.AreEqual(newData, newGraph.Data);

            Assert.AreEqual("Graph", oldGraph.Name);
            Assert.IsTrue(string.IsNullOrEmpty(oldGraph.Data));
        }

        [Test]
        public void SetGraphProperties_Valid_SameValues()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphModified = false;
            controller.OnGraphModified += (g) => { onGraphModified = true; };
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);

            // WHEN
            (Graph oldGraph, Graph newGraph) = controller.SetGraphProperties(new Graph(graph));

            // THEN
            Assert.IsFalse(onGraphModified);
            Assert.IsNull(oldGraph);
            Assert.IsNull(newGraph);

            Assert.AreEqual("Graph", graph.Name);
            Assert.IsTrue(string.IsNullOrEmpty(graph.Data));
        }

        [Test]
        public void SetGraphProperties_NotValid_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphModified = false;
            controller.OnGraphModified += (g) => { onGraphModified = true; };

            // WHEN
            (Graph oldGraph, Graph newGraph) = controller.SetGraphProperties(new()
            {
                Id = 99
            });

            // THEN
            Assert.IsNull(oldGraph);
            Assert.IsNull(newGraph);
            Assert.IsFalse(onGraphModified);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}