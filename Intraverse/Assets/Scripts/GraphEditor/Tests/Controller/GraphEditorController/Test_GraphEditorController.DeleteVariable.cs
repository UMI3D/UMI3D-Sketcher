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
        /// GIVEN : a graph editor controller with a global variable
        /// 
        /// WHEN : then variable is deleted
        /// 
        /// THEN : the variable is correctly deleted and an event is raised
        /// </summary>
        [Test]
        public void DeleteVariable_GlobalVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            GraphVariable created = controller.CreateVariable(0, new GraphVariable()
            {
                Name = "Test",
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(0, created.Id);

            // THEN
            Assert.IsNotNull(deleted);
            Assert.AreEqual(created, deleted);
            Assert.IsTrue(onGraphEditorVariableModified);
            Assert.IsTrue(notified);
            Assert.IsNull(controller.GetVariable(0, created.Id));
        }

        /// <summary>
        /// GIVEN : a graph editor controller, a graph with a variable
        /// 
        /// WHEN : then graph variable is deleted
        /// 
        /// THEN : the variable is correctly deleted and an event is raised
        /// </summary>
        [Test]
        public void DeleteVariable_LocalVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            GraphVariable created = controller.CreateVariable(graph.Id, new GraphVariable()
            {
                Name = "Test",
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            }, string.Empty);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool onGraphVariableModified = false;
            GraphVariable varArgument = null;
            graphController.OnVariableDeleted += (var) => { onGraphVariableModified = true; varArgument = var; };
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(graph.Id, created.Id);

            // THEN
            Assert.IsNotNull(deleted);
            Assert.AreEqual(created, deleted);
            Assert.IsTrue(onGraphEditorVariableModified);
            Assert.IsTrue(notified);
            Assert.IsNull(controller.GetVariable(graph.Id, created.Id));

            Assert.IsTrue(onGraphVariableModified);
            Assert.AreEqual(deleted, varArgument);
            Assert.AreEqual(0, graph.Variables.Count);
        }

        /// <summary>
        /// GIVEN : a graph editor controller
        /// 
        /// WHEN : a non existing global variable is deleted
        /// 
        /// THEN : a log error is displayed and no event is raised
        /// </summary>
        [Test]
        public void DeleteVariable_NonExistingGlobalVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(0, 99);

            // THEN
            Assert.IsNull(deleted);
            Assert.IsFalse(onGraphEditorVariableModified);
            Assert.IsFalse(notified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        /// <summary>
        /// GIVEN : a graph editor controller
        /// 
        /// WHEN : a graph variable of an non existing graph is deleted
        /// 
        /// THEN : a log error is displayed and no event is raised
        /// </summary>
        [Test]
        public void DeleteVariable_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(99, 99);

            // THEN
            Assert.IsNull(deleted);
            Assert.IsFalse(onGraphEditorVariableModified);
            Assert.IsFalse(notified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        /// <summary>
        /// GIVEN : a graph editor controller with a graph
        /// 
        /// WHEN : a non existing graph variable is deleted
        /// 
        /// THEN : a log error is displayed and no events are raised
        /// </summary>
        [Test]
        public void DeleteVariable_NonExistingLocalVariable()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool onGraphVariableModified = false;
            graphController.OnVariableDeleted += (var) => onGraphVariableModified = true;

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(graph.Id, 99);

            // THEN
            Assert.IsNull(deleted);
            Assert.IsFalse(onGraphEditorVariableModified);
            Assert.IsFalse(notified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
            Assert.IsFalse(onGraphVariableModified);
        }

        /// <summary>
        /// GIVEN : a graph editor controller with a instance graph
        /// 
        /// WHEN : a graph variable is deleted
        /// 
        /// THEN : a log error is displayed and no events are raised
        /// </summary>
        [Test]
        public void DeleteVariable_GraphInstance()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onGraphEditorVariableModified = false;
            controller.OnGraphVariableModified += (_) => onGraphEditorVariableModified = true;
            bool notified = false;
            controller.SubscribeOnVariableDeleted((graphId, varId) => notified = true);
            Graph graph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            graph.IsInstance = true;
            IGraphController graphController = controller.GetGraphController(graph.Id);
            bool onGraphVariableModified = false;
            graphController.OnVariableDeleted += (var) => onGraphVariableModified = true;

            // WHEN
            GraphVariable deleted = controller.DeleteVariable(graph.Id, 99);

            // THEN
            Assert.IsNull(deleted);
            Assert.IsFalse(onGraphEditorVariableModified);
            Assert.IsFalse(notified);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
            Assert.IsFalse(onGraphVariableModified);
        }
    }
}