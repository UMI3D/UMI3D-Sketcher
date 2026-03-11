using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a valid graph editor controller and a valid graph
        /// 
        /// WHEN : a function is created
        /// 
        /// THEN : a function is created, its fields are correctly set,
        /// the graph editor controller has raised and event,
        /// the graph is modified and has raised an event
        /// </summary>
        [Test]
        public void CreateFunction_NoDefaultValue()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphFunctionModified = false;
            Graph graphModified = null;
            controller.OnGraphFunctionModified += (Graph graph) =>
            {
                graphModified = graph;
                onGraphFunctionModified = true;
            };
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            };

            // WHEN
            GraphFunction created = controller.CreateGraphFunction(graph.Id, template, string.Empty);

            // THEN
            Assert.IsNotNull(created);
            Assert.IsTrue(created.ContentEquals(template));

            Assert.IsTrue(onGraphFunctionModified);
            Assert.IsNotNull(graphModified);
            Assert.AreEqual(graph, graphModified);

            Assert.AreEqual(1, graph.Functions.Count);
            Assert.AreEqual(created, graph.Functions[0]);
            Assert.IsNotNull(controller.GetGraphFunction(graph.Id, created.Id));
            Assert.AreEqual(created, controller.GetGraphFunction(graph.Id, created.Id));
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller and an instance graph
        /// 
        /// WHEN : a function is created
        /// 
        /// THEN : no function is created, the graph is not modified, no events are raised and a log error is displayed.
        /// </summary>
        [Test]
        public void CreateFunction_GraphInstance()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphFunctionModified = false;
            controller.OnGraphFunctionModified += (Graph _) => onGraphFunctionModified = true;
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            graph.IsInstance = true;
            IGraphController graphController = controller.GetGraphController(graph.Id);

            GraphFunction template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            };

            // WHEN
            GraphFunction created = controller.CreateGraphFunction(graph.Id, template, string.Empty);

            // THEN
            Assert.IsNull(created);
            Assert.AreEqual(0, graph.Functions.Count);
            Assert.IsFalse(onGraphFunctionModified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), true), Times.Once());
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller
        /// 
        /// WHEN : a function is created for a non existing graph
        /// 
        /// THEN : no function is created, no events are raised and a log error is displayed
        /// </summary>
        [Test]
        public void CreateFunction_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphFunctionModified = false;
            controller.OnGraphFunctionModified += (Graph graph) => onGraphFunctionModified = true;
            GraphFunction template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Filter = "Test",
            };

            // WHEN
            GraphFunction created = controller.CreateGraphFunction(99, template, string.Empty);

            // THEN
            Assert.IsNull(created);
            Assert.IsFalse(onGraphFunctionModified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}