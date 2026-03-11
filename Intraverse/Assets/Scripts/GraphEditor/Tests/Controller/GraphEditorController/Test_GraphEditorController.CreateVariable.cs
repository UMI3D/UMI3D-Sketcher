using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a valid graph editor controller
        /// 
        /// WHEN : a global variable is created
        /// 
        /// THEN : a global variable is created, its fields are correctly set
        /// and the graph editor controller has raised and event.
        /// </summary>
        [Test]
        public void CreateVariable_Global_NoDefaultValue()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphVariableModified = false;
            Graph graphModified = null;
            controller.OnGraphVariableModified += (Graph graph) =>
            {
                graphModified = graph;
                onGraphVariableModified = true;
            };
            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };

            // WHEN
            GraphVariable created = controller.CreateVariable(0, template, string.Empty);

            // THEN
            Assert.IsNotNull(created);
            Assert.IsTrue(created.ContentEquals(template));
            Assert.IsTrue(onGraphVariableModified);
            Assert.IsNull(graphModified);
            Assert.IsNotNull(controller.GetVariable(0, created.Id));
            Assert.AreEqual(created, controller.GetVariable(0, created.Id));
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller
        /// 
        /// WHEN : a global variable is created with a default value
        /// 
        /// THEN : a global variable is created, its fields are correctly set
        /// and the graph editor controller has raised and event.
        /// </summary>
        [Test]
        public void CreateVariable_Global_DefaultValue()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphVariableModified = false;
            Graph graphModified = null;
            controller.OnGraphVariableModified += (Graph graph) =>
            {
                graphModified = graph;
                onGraphVariableModified = true;
            };
            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };
            string defaultValue = "Foo";

            // WHEN
            GraphVariable created = controller.CreateVariable(0, template, defaultValue);

            // THEN
            Assert.IsNotNull(created);
            Assert.AreEqual(defaultValue, created.Data, created.Data);
            Assert.IsTrue(onGraphVariableModified);
            Assert.IsNull(graphModified);
            Assert.IsNotNull(controller.GetVariable(0, created.Id));
            Assert.AreEqual(created, controller.GetVariable(0, created.Id));
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller and a valid graph
        /// 
        /// WHEN : a local variable is created
        /// 
        /// THEN : a local variable is created, its fields are correctly set,
        /// the graph editor controller has raised and event,
        /// the graph is modified and has raised an event
        /// </summary>
        [Test]
        public void CreateVariable_Local_NoDefaultValue()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphVariableModified = false;
            Graph graphModified = null;
            controller.OnGraphVariableModified += (Graph graph) =>
            {
                graphModified = graph;
                onGraphVariableModified = true;
            };
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool onVariableCreated = false;
            GraphVariable varArgument = null;
            graphController.OnVariableCreated += (var) =>
            {
                onVariableCreated = true;
                varArgument = var;
            };
            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };

            // WHEN
            GraphVariable created = controller.CreateVariable(graph.Id, template, string.Empty);

            // THEN
            Assert.IsNotNull(created);
            Assert.IsTrue(created.ContentEquals(template));

            Assert.IsTrue(onGraphVariableModified);
            Assert.IsNotNull(graphModified);
            Assert.AreEqual(graph, graphModified);

            Assert.AreEqual(1, graph.Variables.Count);
            Assert.AreEqual(created, graph.Variables[0]);
            Assert.IsTrue(onVariableCreated);
            Assert.AreEqual(varArgument, created);
            Assert.IsNotNull(controller.GetVariable(graph.Id, created.Id));
            Assert.AreEqual(created, controller.GetVariable(graph.Id, created.Id));
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller and a valid graph
        /// 
        /// WHEN : a local variable is created with a default value
        /// 
        /// THEN : a local variable is created, its fields are correctly set,
        /// the graph editor controller has raised and event,
        /// the graph is modified and has raised an event
        /// </summary>
        [Test]
        public void CreateVariable_Local_DefaultValue()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };
            string defaultValue = "Foo";

            // WHEN
            GraphVariable created = controller.CreateVariable(graph.Id, template, defaultValue);

            // THEN
            Assert.IsNotNull(created);
            Assert.AreEqual(defaultValue, created.Data);

            Assert.AreEqual(created, graph.Variables[0]);
            Assert.IsNotNull(controller.GetVariable(graph.Id, created.Id));
            Assert.AreEqual(created, controller.GetVariable(graph.Id, created.Id));
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller and an instance graph
        /// 
        /// WHEN : a local variable is created 
        /// 
        /// THEN : no variable is created, the graph is not modified, no events are raised and a log error is displayed.
        /// </summary>
        [Test]
        public void CreateVariable_GraphInstance()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphVariableModified = false;
            controller.OnGraphVariableModified += (Graph _) => onGraphVariableModified = true;
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            graph.IsInstance = true;
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool onVariableCreated = false;
            graphController.OnVariableCreated += (var) => onVariableCreated = true;

            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };

            // WHEN
            GraphVariable created = controller.CreateVariable(graph.Id, template, string.Empty);

            // THEN
            Assert.IsNull(created);
            Assert.AreEqual(0, graph.Variables.Count);
            Assert.IsFalse(onGraphVariableModified);
            Assert.IsFalse(onVariableCreated);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), true), Times.Once());
        }

        /// <summary>
        /// GIVEN : a valid graph editor controller
        /// 
        /// WHEN : a local variable is created for a non existing graph
        /// 
        /// THEN : no variable is created, no events are raised and a log error is displayed
        /// </summary>
        [Test]
        public void CreateVariable_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphVariableModified = false;
            controller.OnGraphVariableModified += (Graph graph) => onGraphVariableModified = true;
            GraphVariable template = new()
            {
                Name = "Variable",
                Type = typeof(string).AssemblyQualifiedName,
                Editable = true,
                Filter = "Test",
                GraphVariableType = GraphVariableType.Variable,
            };

            // WHEN
            GraphVariable created = controller.CreateVariable(99, template, string.Empty);

            // THEN
            Assert.IsNull(created);
            Assert.IsFalse(onGraphVariableModified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}

